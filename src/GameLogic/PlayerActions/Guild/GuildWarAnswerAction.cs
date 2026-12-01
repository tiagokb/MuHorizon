// <copyright file="GuildWarAnswerAction.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlayerActions.Guild;

using System.ComponentModel;
using MUnique.OpenMU.GameLogic.GuildWar;
using MUnique.OpenMU.GameLogic.Views.Guild;

/// <summary>
/// Action to handle the response of the requested guild master about the guild war.
/// </summary>
public class GuildWarAnswerAction
{
    /// <summary>
    /// Processes the answer.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="isWarAccepted">The answer.</param>
    public async ValueTask ProcessAnswerAsync(Player player, bool isWarAccepted)
    {
        if (player.GuildWarContext is not { } guildWarContext
            || guildWarContext.Requester is not { } requester)
        {
            await player.InvokeViewPlugInAsync<IShowShowGuildWarRequestResultPlugIn>(p => p.ShowResultAsync(GuildWarRequestResult.GuildNotFound)).ConfigureAwait(false);
            return;
        }

        if (!isWarAccepted
            || requester.GuildWarContext is not { } requesterGuildWarContext)
        {
            player.GuildWarContext = null;
            requester.GuildWarContext = null;
            return;
        }

        guildWarContext.State = GuildWarState.Started;
        requesterGuildWarContext.State = GuildWarState.Started;
        var playerTeam = this.GetTeamPlayers(player);
        var requesterTeam = this.GetTeamPlayers(requester);
        var score = guildWarContext.Score;
#pragma warning disable VSTHRD101 // Avoid unsupported async delegates
        score.PropertyChanged += async (_, args) =>
        {
            try
            {
                if (args.PropertyName != nameof(score.HasEnded))
                {
                    return;
                }

                guildWarContext.State = GuildWarState.Ended;
                requesterGuildWarContext.State = GuildWarState.Ended;
                if (player.GameContext is IGameServerContext gameContext && score.Winners.HasValue)
                {
                    var winner = score.Winners == player.GuildWarContext.Team ? player.GuildStatus!.GuildId : requester.GuildStatus!.GuildId;
                    await gameContext.GuildServer.IncreaseGuildScoreAsync(winner).ConfigureAwait(false);
                }
            }
            catch
            {
                // must be catched because it's async void.
            }
        };
#pragma warning restore VSTHRD101 // Avoid unsupported async delegates

        foreach (var guildPlayer in playerTeam)
        {
            guildPlayer.GuildWarContext = guildWarContext;
            await guildPlayer.InvokeViewPlugInAsync<IShowGuildWarDeclaredPlugIn>(p => p.ShowDeclaredAsync()).ConfigureAwait(false);
            await guildPlayer.InvokeViewPlugInAsync<IGuildWarScoreUpdatePlugIn>(p => p.UpdateScoreAsync()).ConfigureAwait(false);
            RegisterScoreChangedEventWeakly(guildPlayer, score);
        }

        foreach (var guildPlayer in requesterTeam)
        {
            guildPlayer.GuildWarContext = requesterGuildWarContext;
            await guildPlayer.InvokeViewPlugInAsync<IShowGuildWarDeclaredPlugIn>(p => p.ShowDeclaredAsync()).ConfigureAwait(false);
            await guildPlayer.InvokeViewPlugInAsync<IGuildWarScoreUpdatePlugIn>(p => p.UpdateScoreAsync()).ConfigureAwait(false);
            RegisterScoreChangedEventWeakly(guildPlayer, score);
        }
    }

    private static void RegisterScoreChangedEventWeakly(Player guildPlayer, GuildWarScore score)
    {
        var playerReference = new WeakReference<Player>(guildPlayer);

#pragma warning disable VSTHRD100 // Avoid async void methods
        async void OnScorePropertyChanged(object? sender, PropertyChangedEventArgs args)
#pragma warning restore VSTHRD100 // Avoid async void methods
        {
            try
            {
                if (playerReference.TryGetTarget(out var p))
                {
                    await OnScoreChangedAsync(score, p, args).ConfigureAwait(false);
                }
                else
                {
                    score.PropertyChanged -= OnScorePropertyChanged;
                }
            }
            catch (Exception ex)
            {
                guildPlayer.Logger.LogError(ex, "Error handling a changed guild war score.");
            }
        }

        score.PropertyChanged += OnScorePropertyChanged;
    }

    private static async ValueTask OnScoreChangedAsync(GuildWarScore score, Player player, PropertyChangedEventArgs args)
    {
        try
        {
            if (args.PropertyName == nameof(score.HasEnded))
            {
                if (player.GuildWarContext is { } context)
                {
                    var isWinner = context.Team == score.Winners;
                    await player.InvokeViewPlugInAsync<IShowGuildWarResultPlugIn>(p => p.ShowResultAsync(context.EnemyTeamName, isWinner ? GuildWarResult.Won : GuildWarResult.Lost)).ConfigureAwait(false);
                    player.GuildWarContext = null;
                }
            }
            else
            {
                await player.InvokeViewPlugInAsync<IGuildWarScoreUpdatePlugIn>(p => p.UpdateScoreAsync()).ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            player.Logger.LogError(ex, "Unexpected error when notifying the player about a guild war score update");
        }
    }

    private ICollection<Player> GetTeamPlayers(Player guildMaster)
    {
        if (guildMaster.Party is { } party)
        {
            return party.PartyList.OfType<Player>().Where(p => p.GuildStatus?.GuildId == guildMaster.GuildStatus?.GuildId).ToList();
        }

        return new List<Player>(1) { guildMaster };
    }
}