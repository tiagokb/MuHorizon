// <copyright file="RavenIntelligence.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.NPC;

using MUnique.OpenMU.GameLogic.Attributes;
using MUnique.OpenMU.GameLogic.Pet;
using MUnique.OpenMU.GameLogic.Views.World;

/// <summary>
/// The Dark Lord's raven as a companion in the world: moves and picks targets like a summon
/// (<see cref="CompanionMode"/>), but hits with the owner's raven stats (pet level, raven damage),
/// as the legacy raven did.
/// </summary>
public sealed class RavenIntelligence : SummonedMonsterIntelligence
{
    private static readonly TimeSpan RegenerationInterval = TimeSpan.FromSeconds(1);

    private readonly AttackerSurrogate _attacker;

    /// <summary>
    /// When the raven was last hit. Starts as just hit, so re-equipping it doesn't count as leaving the combat.
    /// </summary>
    private DateTime _lastHitUtc = DateTime.UtcNow;

    private DateTime _nextRegenerationUtc;

    /// <summary>
    /// Initializes a new instance of the <see cref="RavenIntelligence"/> class.
    /// </summary>
    /// <param name="owner">The owner.</param>
    public RavenIntelligence(Player owner)
        : base(owner)
    {
        this._attacker = new AttackerSurrogate(owner, new RavenAttributeSystem(owner));
    }

    /// <summary>
    /// Recovers health once per second while neither the raven nor its owner is in combat.
    /// </summary>
    public async ValueTask RegenerateAsync()
    {
        var now = DateTime.UtcNow;
        if (now < this._nextRegenerationUtc)
        {
            return;
        }

        this._nextRegenerationUtc = now + RegenerationInterval;
        var configuration = this.Owner.GameContext.Configuration;
        if (this.Owner.IsInCombat || now - this._lastHitUtc < TimeSpan.FromSeconds(configuration.CombatLockSeconds))
        {
            return;
        }

        var monster = this.Monster;
        var amount = (int)Math.Ceiling(monster.Attributes[Stats.MaximumHealth] * configuration.PetCompanionRegenPercent / 100);
        if (monster.TryHeal(amount))
        {
            await monster.ForEachWorldObserverAsync<IPlayerVitalsPlugIn>(p => p.ShowVitalsAsync(monster), true).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public override void RegisterHit(IAttacker attacker)
    {
        this._lastHitUtc = DateTime.UtcNow;
        base.RegisterHit(attacker);
    }

    /// <inheritdoc />
    protected override async ValueTask AttackTargetAsync(IAttackable target)
    {
        await target.AttackByAsync(this._attacker, null, false).ConfigureAwait(false);
        await this.Monster.ForEachWorldObserverAsync<IShowAnimationPlugIn>(
            p => p.ShowMonsterAttackAnimationAsync(this.Monster, target, this.Monster.GetDirectionTo(target)),
            true).ConfigureAwait(false);
    }
}
