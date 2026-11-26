using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Intersect.Server.Database.GameData;

#nullable disable

namespace Intersect.Server.Migrations.Sqlite.Game
{
    /// <summary>Renames legacy StatRange_* columns to the 6 Zodiac stats and adds StatRange_Luck.</summary>
    [DbContext(typeof(SqliteGameContext))]
    [Migration("20261127114500_ZodiacSixStats")]
    public partial class ZodiacSixStats : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(name: "StatRange_Attack_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Strength_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Attack_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Strength_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_MagicResist_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Spirit_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_MagicResist_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Spirit_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Speed_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Dexterity_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Speed_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Dexterity_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Defense_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Stamina_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Defense_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Stamina_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_AbilityPower_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Intelligence_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_AbilityPower_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Intelligence_LowRange");
            migrationBuilder.AddColumn<int>(name: "StatRange_Luck_HighRange", table: "Items_EquipmentProperties", type: "INTEGER", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "StatRange_Luck_LowRange", table: "Items_EquipmentProperties", type: "INTEGER", nullable: false, defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(name: "StatRange_Strength_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Attack_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Strength_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Attack_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Spirit_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_MagicResist_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Spirit_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_MagicResist_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Dexterity_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Speed_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Dexterity_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Speed_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Stamina_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_Defense_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Stamina_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_Defense_LowRange");
            migrationBuilder.RenameColumn(name: "StatRange_Intelligence_HighRange", table: "Items_EquipmentProperties", newName: "StatRange_AbilityPower_HighRange");
            migrationBuilder.RenameColumn(name: "StatRange_Intelligence_LowRange", table: "Items_EquipmentProperties", newName: "StatRange_AbilityPower_LowRange");
            migrationBuilder.DropColumn(name: "StatRange_Luck_HighRange", table: "Items_EquipmentProperties");
            migrationBuilder.DropColumn(name: "StatRange_Luck_LowRange", table: "Items_EquipmentProperties");
        }
    }
}
