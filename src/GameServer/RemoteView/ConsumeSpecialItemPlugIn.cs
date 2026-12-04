// <copyright file="ConsumeSpecialItemPlugIn.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView;

using System.Runtime.InteropServices;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.GameLogic.Views;
using MUnique.OpenMU.Network.Packets.ServerToClient;
using MUnique.OpenMU.PlugIns;

/// <summary>
/// The default implementation of the <see cref="IConsumeSpecialItemPlugIn"/> which is forwarding everything to the game client with specific data packets.
/// </summary>
[PlugIn]
[Display(Name = nameof(PlugInResources.ConsumeSpecialItemPlugIn_Name), Description = nameof(PlugInResources.ConsumeSpecialItemPlugIn_Description), ResourceType = typeof(PlugInResources))]
[Guid("a31546d8-bf79-43dd-872c-52f24ea9bca9")]
public class ConsumeSpecialItemPlugIn : IConsumeSpecialItemPlugIn
{
    private readonly RemotePlayer _player;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsumeSpecialItemPlugIn"/> class.
    /// </summary>
    /// <param name="player">The player.</param>
    public ConsumeSpecialItemPlugIn(RemotePlayer player) => this._player = player;

    /// <inheritdoc />
    public ValueTask ConsumeSpecialItemAsync(Item item, ushort effectTimeInSeconds)
    {
        // No consumable with a client-side effect is left.
        return ValueTask.CompletedTask;
    }
}