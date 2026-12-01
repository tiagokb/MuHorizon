// <copyright file="BotPvpRules.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Bots;

/// <summary>
/// The single source of truth for when a server-side bot may attack a player: only in a running mini game
/// with player killing, or to fight back where <see cref="PvpRules"/> allow it.
/// </summary>
public static class BotPvpRules
{
    /// <summary>
    /// Determines whether the bot may attack the given player.
    /// </summary>
    /// <param name="bot">The bot (or offline player) which wants to attack.</param>
    /// <param name="target">The player it wants to attack.</param>
    /// <returns><c>true</c> if the bot may attack; otherwise, <c>false</c>.</returns>
    public static bool IsLegalPvpTarget(Player bot, Player target)
    {
        // Gated on the running state, so bots don't swing at players during the countdown before the event starts.
        if (!ReferenceEquals(bot, target)
            && bot.CurrentMiniGame is { AllowPlayerKilling: true, IsEventRunning: true } miniGame
            && ReferenceEquals(target.CurrentMiniGame, miniGame))
        {
            return true;
        }

        return bot is Offline.OfflinePlayer { RecentAggressor: { } aggressor }
               && ReferenceEquals(aggressor, target)
               && PvpRules.CanAttack(bot, target);
    }
}
