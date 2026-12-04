// <copyright file="Arena.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix.Maps;

using MUnique.OpenMU.DataModel.Configuration;

/// <summary>
/// Initialization for the Arena map.
/// </summary>
internal class Arena : Initialization.BaseMapInitializer
{
    /// <summary>
    /// The default number of the map.
    /// </summary>
    internal const byte Number = 6;

    /// <summary>
    /// The default name of the map.
    /// </summary>
    internal const string Name = "Arena";

    /// <summary>
    /// Initializes a new instance of the <see cref="Arena"/> class.
    /// </summary>
    /// <param name="context">The context.</param>
    /// <param name="gameConfiguration">The game configuration.</param>
    public Arena(IContext context, GameConfiguration gameConfiguration)
        : base(context, gameConfiguration)
    {
    }

    /// <inheritdoc/>
    protected override byte MapNumber => Number;

    /// <inheritdoc/>
    protected override string MapName => Name;

    /// <inheritdoc/>
    protected override IEnumerable<MonsterSpawnArea> CreateNpcSpawns()
    {
        yield return this.CreateMonsterSpawn(1, this.NpcDictionary[240], 58, 58, 140, 140, 1, Direction.SouthWest);
        yield return this.CreateMonsterSpawn(3, this.NpcDictionary[239], 67, 67, 140, 140, 1, Direction.SouthWest);
    }

    /// <inheritdoc/>
    protected override void CreateMonsters()
    {
        // no monsters to create
    }
}