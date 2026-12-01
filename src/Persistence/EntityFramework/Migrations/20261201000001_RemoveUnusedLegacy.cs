// <copyright file="20261201000001_RemoveUnusedLegacy.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;

    /// <inheritdoc />
    public partial class RemoveUnusedLegacy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Equipment doesn't wear until repair exists in the game; what is worn can't be repaired, so it's restored.
            migrationBuilder.Sql("""
                UPDATE config."GameConfiguration" SET "DamagePerOneItemDurability" = 0, "DamagePerOnePetDurability" = 0, "HitsPerOneItemDurability" = 0;

                UPDATE data."Item" i SET "Durability" = d."Durability"
                FROM config."ItemDefinition" d
                WHERE d."Id" = i."DefinitionId" AND d."ItemSlotId" IS NOT NULL AND NOT d."IsAmmunition" AND i."Durability" < d."Durability";
                """);

            // The quests without a window (groups 15, 18, 19), with their reward items and drop groups.
            migrationBuilder.Sql("""
                CREATE TEMP TABLE old_quest ON COMMIT DROP AS
                    SELECT "Id" FROM config."QuestDefinition" WHERE "Group" IN (15, 18, 19);
                CREATE TEMP TABLE old_drop ON COMMIT DROP AS
                    SELECT DISTINCT "DropItemGroupId" AS "Id" FROM config."QuestItemRequirement"
                    WHERE "DropItemGroupId" IS NOT NULL AND "QuestDefinitionId" IN (SELECT "Id" FROM old_quest);
                CREATE TEMP TABLE old_reward ON COMMIT DROP AS
                    SELECT DISTINCT "ItemRewardId" AS "Id" FROM config."QuestReward"
                    WHERE "ItemRewardId" IS NOT NULL AND "QuestDefinitionId" IN (SELECT "Id" FROM old_quest);

                DELETE FROM data."CharacterQuestState" WHERE "Group" IN (15, 18, 19);
                DELETE FROM config."QuestDefinition" WHERE "Id" IN (SELECT "Id" FROM old_quest);
                DELETE FROM data."Item" WHERE "Id" IN (SELECT "Id" FROM old_reward) AND "ItemStorageId" IS NULL
                    AND NOT EXISTS (SELECT 1 FROM config."QuestReward" r WHERE r."ItemRewardId" = "Item"."Id");
                DELETE FROM config."DropItemGroup" g WHERE g."Id" IN (SELECT "Id" FROM old_drop)
                    AND NOT EXISTS (SELECT 1 FROM config."QuestItemRequirement" r WHERE r."DropItemGroupId" = g."Id")
                    AND NOT EXISTS (SELECT 1 FROM config."MiniGameReward" r WHERE r."ItemRewardId" = g."Id")
                    AND NOT EXISTS (SELECT 1 FROM config."GameMapDefinitionDropItemGroup" r WHERE r."DropItemGroupId" = g."Id")
                    AND NOT EXISTS (SELECT 1 FROM config."MonsterDefinitionDropItemGroup" r WHERE r."DropItemGroupId" = g."Id");
                """);

            migrationBuilder.DropTable(name: "ChatServerEndpoint", schema: "config");
            migrationBuilder.DropTable(name: "ChatServerDefinition", schema: "config");
            migrationBuilder.DropColumn(name: "KeyConfiguration", schema: "data", table: "Character");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The removed data can't be restored.
            throw new NotSupportedException();
        }
    }
}
