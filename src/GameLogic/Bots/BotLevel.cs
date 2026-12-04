// <copyright file="BotLevel.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.Bots;

using MUnique.OpenMU.GameLogic.Attributes;

/// <summary>
/// The level the bot logic compares bots, players and monsters by.
/// </summary>
internal static class BotLevel
{
    /// <summary>
    /// Gets the effective level of the player: the character level plus the master level.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The effective level.</returns>
    public static int GetEffectiveLevel(Player player)
        => (int)(player.Attributes?[Stats.Level] ?? 1) + (int)(player.Attributes?[Stats.MasterLevel] ?? 0f);
}
