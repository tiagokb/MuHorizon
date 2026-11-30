// <copyright file="GameTickLoop.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic;

using System.Diagnostics;
using System.Threading;
using Microsoft.Extensions.Logging;
using MUnique.OpenMU.DataModel.Configuration;
using MUnique.OpenMU.GameLogic.Views.World;
using MUnique.OpenMU.Pathfinding;

/// <summary>
/// Drives the per-map game loop at a fixed rate (default 30 Hz).
/// Each tick runs three sequential phases:
///   1. ProcessInputs  — dequeue and apply all pending IPlayerInput for every player.
///   2. TickEntities   — advance IGameTickable objects (walkers, AI, cooldowns — Phase 3+).
///   3. BroadcastSnapshots — send position deltas to observers (Phase 3+).
/// </summary>
public sealed class GameTickLoop
{
    private const int TargetTickMs = 33;
    private const int OvershotWarningMs = 20;

    // Movement speed is derived per-player from Player.MovementSpeedServerUnitsPerSec,
    // which converts the legacy step-delay formula to server-units/sec (speed × 2).
    // Base DW (run speed floor): 15 × 2 = 30 units/sec = 3.75 tiles/sec; with running boots: higher.

    private readonly GameMap _map;

    private static readonly PlayerActions.Trade.TradeCancelAction TradeCancel = new();

    // Vitals (health/shield bars) go out every 6 ticks (~200 ms).
    private const int VitalsEveryTicks = 6;
    private int _vitalsTick;
    private readonly ILogger<GameTickLoop> _logger;
    private CancellationTokenSource? _cts;
    private Task? _loopTask;

    // Last tile position sent for each NPC/monster — used to detect movement between ticks.
    private readonly Dictionary<int, Point> _lastNpcPositions = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="GameTickLoop"/> class.
    /// </summary>
    public GameTickLoop(GameMap map, ILogger<GameTickLoop> logger)
    {
        _map = map;
        _logger = logger;
    }

    /// <summary>
    /// Starts the tick loop in a background task.
    /// </summary>
    public void Start()
    {
        _cts = new CancellationTokenSource();
        _loopTask = Task.Run(() => RunAsync(_cts.Token));
    }

    /// <summary>
    /// Signals the loop to stop and awaits its completion.
    /// </summary>
    public async ValueTask StopAsync()
    {
        if (_cts is null)
        {
            return;
        }

        await _cts.CancelAsync().ConfigureAwait(false);
        if (_loopTask is not null)
        {
            try
            {
                await _loopTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        _cts.Dispose();
        _cts = null;
        _loopTask = null;
    }

    private async Task RunAsync(CancellationToken ct)
    {
        _logger.LogDebug("GameTickLoop started for map {MapId}", _map.MapId);
        var sw = Stopwatch.StartNew();
        var lastTick = sw.Elapsed;

        while (!ct.IsCancellationRequested)
        {
            var tickStart = sw.Elapsed;
            var deltaTime = tickStart - lastTick;
            lastTick = tickStart;

            // Clamp delta to 3× target to avoid "teleports" after GC pauses.
            if (deltaTime > TimeSpan.FromMilliseconds(TargetTickMs * 3))
            {
                deltaTime = TimeSpan.FromMilliseconds(TargetTickMs * 3);
            }

            try
            {
                ResetMovementFlags();
                await ProcessInputsAsync(ct).ConfigureAwait(false);
                TickMovement(deltaTime);
                await TickNpcsAsync(deltaTime, ct).ConfigureAwait(false);
                await TickProjectilesAsync(deltaTime, ct).ConfigureAwait(false);
                await TickDropExpirationAsync(ct).ConfigureAwait(false);
                await UpdateTilePositionsAsync(ct).ConfigureAwait(false);
                await BroadcastSnapshotsAsync(ct).ConfigureAwait(false);
                await BroadcastVitalsAsync(ct).ConfigureAwait(false);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "Unhandled exception in game tick for map {MapId}", _map.MapId);
            }

            var tickMs = (sw.Elapsed - tickStart).TotalMilliseconds;
            if (tickMs > OvershotWarningMs)
            {
                _logger.LogWarning("Tick overshoot on map {MapId}: {Elapsed:F1}ms (target {Target}ms)", _map.MapId, tickMs, TargetTickMs);
            }

            var remaining = TargetTickMs - (int)(sw.Elapsed - tickStart).TotalMilliseconds;
            if (remaining > 0)
            {
                try
                {
                    await Task.Delay(remaining, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        _logger.LogDebug("GameTickLoop stopped for map {MapId}", _map.MapId);
    }

    private async ValueTask TickNpcsAsync(TimeSpan deltaTime, CancellationToken ct)
    {
        foreach (var monster in _map.Monsters)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            await monster.TickAsync(deltaTime).ConfigureAwait(false);
        }
    }

    private async ValueTask TickProjectilesAsync(TimeSpan deltaTime, CancellationToken ct)
    {
        foreach (var projectile in _map.Projectiles.ToList())
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            await projectile.TickAsync(deltaTime).ConfigureAwait(false);
        }
    }

    private async ValueTask TickDropExpirationAsync(CancellationToken ct)
    {
        var expireBefore = DateTime.UtcNow - _map.ItemDropDuration;

        foreach (var drop in _map.DroppedItems.Where(d => d.DroppedAt < expireBefore).ToList())
        {
            if (ct.IsCancellationRequested)
            {
                return;
            }

            await drop.ExpireAsync().ConfigureAwait(false);
        }

        foreach (var money in _map.DroppedMoneys.Where(m => m.DroppedAt < expireBefore).ToList())
        {
            if (ct.IsCancellationRequested)
            {
                return;
            }

            await money.DisposeAsync().ConfigureAwait(false);
        }
    }

    private void ResetMovementFlags()
    {
        foreach (var player in _map.Players)
        {
            player.HasMovedThisTick = false;
        }
    }

    private async ValueTask ProcessInputsAsync(CancellationToken ct)
    {
        foreach (var player in _map.Players)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            if (player.MarketBusy)
            {
                // Locked by the market: nothing may touch the inventory, zen or position meanwhile.
                player.InputQueue.Clear();
                continue;
            }

            while (player.InputQueue.TryDequeue(out var input))
            {
                await input.HandleAsync(player).ConfigureAwait(false);
            }

            await Inputs.CastController.UpdateAsync(player).ConfigureAwait(false);
            await Missions.MissionService.OnTickAsync(player).ConfigureAwait(false);
            await Challenges.ChallengeService.UpdateAsync(player).ConfigureAwait(false);
            if (player.PetCompanionRespawnAt is { } respawnAt && respawnAt <= DateTime.UtcNow)
            {
                await player.UpdatePetCompanionAsync().ConfigureAwait(false);
            }

            if (player.PetCompanion?.Intelligence is NPC.RavenIntelligence raven)
            {
                await raven.RegenerateAsync().ConfigureAwait(false);
            }
        }
    }

    private void TickMovement(TimeSpan deltaTime)
    {
        var dt = (float)deltaTime.TotalSeconds;
        foreach (var player in _map.Players)
        {
            if (player.MarketBusy || player.ContinuousWalkTarget is not { } target)
            {
                continue;
            }

            // Crowd control (stun, sleep, freeze) stops the walk; the player has to move again afterwards.
            if (Inputs.SkillCastRules.IsCrowdControlled(player))
            {
                player.ContinuousWalkTarget = null;
                continue;
            }

            var pos = player.ContinuousPosition;
            var dx = target.X - pos.X;
            var dy = target.Y - pos.Y;
            var distSq = dx * dx + dy * dy;
            var stepDist = player.MovementSpeedServerUnitsPerSec * dt;

            if (distSq <= stepDist * stepDist)
            {
                player.ContinuousPosition = target;
                player.ContinuousWalkTarget = null;
            }
            else
            {
                var dist = MathF.Sqrt(distSq);
                player.ContinuousPosition = new Vector2F(
                    pos.X + dx / dist * stepDist,
                    pos.Y + dy / dist * stepDist);
            }

            player.HasMovedThisTick = true;
        }
    }

    private async ValueTask UpdateTilePositionsAsync(CancellationToken ct)
    {
        foreach (var player in _map.Players)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            if (!player.HasMovedThisTick)
            {
                continue;
            }

            var oldTile = player.Position;
            var newTile = player.ContinuousPosition.ToTile();
            await player.UpdateMapTileAsync(newTile).ConfigureAwait(false);

            // Stepping onto a gate warps the player; processed with its inputs in the next tick.
            if (newTile != oldTile && FindEnterGate(newTile) is { } gate)
            {
                player.InputQueue.Enqueue(new Inputs.EnterGateInput(gate));
            }

            // Walking away from the NPC whose window is open closes it (once, when leaving its range).
            if (player.OpenedNpc is { } npc
                && IsNear(oldTile, npc.Position, Inputs.LeaveNpcInput.LeaveRangeTiles)
                && !IsNear(newTile, npc.Position, Inputs.LeaveNpcInput.LeaveRangeTiles))
            {
                player.InputQueue.Enqueue(new Inputs.LeaveNpcInput());
            }

            // Walking away from the trading partner cancels the trade (also a pending request).
            if (player.TradingPartner is Player partner
                && IsNear(oldTile, partner.Position, Inputs.LeaveNpcInput.LeaveRangeTiles)
                && !IsNear(newTile, partner.Position, Inputs.LeaveNpcInput.LeaveRangeTiles))
            {
                player.InputQueue.Enqueue(new Inputs.ActionInput(p => TradeCancel.CancelTradeAsync(p)));
            }
        }
    }

    private static bool IsNear(Point a, Point b, int tiles) =>
        Math.Abs(a.X - b.X) <= tiles && Math.Abs(a.Y - b.Y) <= tiles;

    private EnterGate? FindEnterGate(Point tile) =>
        _map.Definition.EnterGates.FirstOrDefault(g =>
            tile.X >= g.X1 && tile.X <= g.X2 && tile.Y >= g.Y1 && tile.Y <= g.Y2);

    // Health/shield bars of players for the players around them: at most every few ticks, and only
    // when the values changed (damage, healing, regeneration).
    private async ValueTask BroadcastVitalsAsync(CancellationToken ct)
    {
        if (++_vitalsTick < VitalsEveryTicks)
        {
            return;
        }

        _vitalsTick = 0;
        foreach (var player in _map.Players)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            if (player.Attributes is not { } attributes)
            {
                continue;
            }

            var vitals = ((int)attributes[Attributes.Stats.CurrentHealth], (int)attributes[Attributes.Stats.CurrentShield]);
            if (vitals == player.LastBroadcastVitals)
            {
                continue;
            }

            player.LastBroadcastVitals = vitals;
            await player.ForEachWorldObserverAsync<IPlayerVitalsPlugIn>(p => p.ShowVitalsAsync(player), false).ConfigureAwait(false);
        }
    }

    private async ValueTask BroadcastSnapshotsAsync(CancellationToken ct)
    {
        var positions = _map.Players
            .Where(p => p.HasMovedThisTick)
            .Select(p => ((uint)p.Id, p.ContinuousPosition.X, p.ContinuousPosition.Y))
            .ToList();

        // Include monsters whose tile position changed since the last broadcast.
        foreach (var monster in _map.Monsters)
        {
            var pos = monster.Position;
            if (!_lastNpcPositions.TryGetValue(monster.Id, out var last) || last != pos)
            {
                _lastNpcPositions[monster.Id] = pos;
                var wp = Vector2F.FromTile(pos);
                positions.Add(((uint)monster.Id, wp.X, wp.Y));
            }
        }

        if (positions.Count == 0)
        {
            return;
        }

        foreach (var player in _map.Players)
        {
            if (ct.IsCancellationRequested)
            {
                break;
            }

            await player.InvokeViewPlugInAsync<ISnapshotPlugIn>(p => p.SendSnapshotAsync(positions)).ConfigureAwait(false);
        }
    }
}
