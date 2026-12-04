// <copyright file="20261203000001_RemoveSocketsHarmonyGuardian.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class RemoveSocketsHarmonyGuardian : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Sockets, the level 380 (guardian) option and Jewel of Harmony were removed; the data comes from a re-initialization.
            migrationBuilder.DropColumn(name: "Weight", schema: "config", table: "IncreasableItemOption");
            migrationBuilder.DropColumn(name: "SocketCount", schema: "data", table: "Item");
            migrationBuilder.DropColumn(name: "MaximumSockets", schema: "config", table: "ItemDefinition");
            migrationBuilder.DropColumn(name: "SuccessPercentageAdditionForGuardianItem", schema: "config", table: "SimpleCraftingSettings");
            migrationBuilder.DropColumn(name: "SuccessPercentageAdditionForSocketItem", schema: "config", table: "SimpleCraftingSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The removed data can't be restored.
            throw new NotSupportedException();
        }
    }
}
