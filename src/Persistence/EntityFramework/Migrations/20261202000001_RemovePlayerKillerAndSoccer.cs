// <copyright file="20261202000001_RemovePlayerKillerAndSoccer.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class RemovePlayerKillerAndSoccer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE config."PlugInConfiguration" SET "CustomConfiguration" = NULL WHERE "TypeId" = 'ca9eacac-1bd4-44ba-9187-c9f2cef4e254';

                DELETE FROM config."MonsterSpawnArea" WHERE "MonsterDefinitionId" IN
                    (SELECT "Id" FROM config."MonsterDefinition" WHERE "Number" IN (200, 543, 544));
                DELETE FROM config."MonsterDefinition" WHERE "Number" IN (200, 543, 544);
                """);

            // The foreign key cascades from the battle zone to the map, so it goes first.
            migrationBuilder.DropForeignKey(name: "FK_GameMapDefinition_BattleZoneDefinition_BattleZoneId", schema: "config", table: "GameMapDefinition");
            migrationBuilder.DropColumn(name: "BattleZoneId", schema: "config", table: "GameMapDefinition");
            migrationBuilder.DropTable(name: "BattleZoneDefinition", schema: "config");
            migrationBuilder.DropTable(name: "Rectangle", schema: "config");
            migrationBuilder.DropColumn(name: "ArePlayerKillersAllowedToEnter", schema: "config", table: "MiniGameDefinition");
            migrationBuilder.DropColumn(name: "PlayerKillCount", schema: "data", table: "Character");
            migrationBuilder.DropColumn(name: "StateRemainingSeconds", schema: "data", table: "Character");
            migrationBuilder.DropColumn(name: "State", schema: "data", table: "Character");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The removed data can't be restored.
            throw new NotSupportedException();
        }
    }
}
