// <copyright file="20261204000001_RemoveAmmoFruitsVaultPin.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class RemoveAmmoFruitsVaultPin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ammunition, fruits and the vault pin were removed; the data comes from a re-initialization.
            migrationBuilder.DropColumn(name: "IsAmmunition", schema: "config", table: "ItemDefinition");
            migrationBuilder.DropColumn(name: "FruitCalculation", schema: "config", table: "CharacterClass");
            migrationBuilder.DropColumn(name: "UsedFruitPoints", schema: "data", table: "Character");
            migrationBuilder.DropColumn(name: "UsedNegFruitPoints", schema: "data", table: "Character");
            migrationBuilder.DropColumn(name: "VaultPassword", schema: "data", table: "Account");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The removed data can't be restored.
            throw new NotSupportedException();
        }
    }
}
