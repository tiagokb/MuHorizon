// <copyright file="20261202000002_RemoveSeasonalNpcs.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class RemoveSeasonalNpcs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seasonal NPCs and the entrance NPCs of events which don't exist (Illusion Temple, Doppelganger, Imperial Guardian).
            migrationBuilder.Sql("""
                DELETE FROM config."MonsterSpawnArea" WHERE "MonsterDefinitionId" IN (SELECT "Id" FROM config."MonsterDefinition" WHERE "Number" IN (236, 379, 385, 467, 468, 469, 470, 471, 472, 473, 474, 475, 478, 522, 540, 579));
                DELETE FROM config."MonsterDefinition" WHERE "Number" IN (236, 379, 385, 467, 468, 469, 470, 471, 472, 473, 474, 475, 478, 522, 540, 579);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The removed data can't be restored.
            throw new NotSupportedException();
        }
    }
}
