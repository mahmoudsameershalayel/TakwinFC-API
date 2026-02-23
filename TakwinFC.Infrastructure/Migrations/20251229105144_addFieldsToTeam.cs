using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TakwinFC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addFieldsToTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teams_AcademyId_Name",
                table: "Teams");

            migrationBuilder.AddColumn<int>(
                name: "CoachId",
                table: "Teams",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurrentPlayers",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Formation",
                table: "Teams",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Teams",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KitColor",
                table: "Teams",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Level",
                table: "Teams",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MaxCapacity",
                table: "Teams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Teams",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "active");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_AcademyId_BranchId_Name",
                table: "Teams",
                columns: new[] { "AcademyId", "BranchId", "Name" },
                unique: true,
                filter: "[BranchId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_CoachId",
                table: "Teams",
                column: "CoachId");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_Level",
                table: "Teams",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_Season",
                table: "Teams",
                column: "Season");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Team_CurrentPlayers",
                table: "Teams",
                sql: "[CurrentPlayers] >= 0 AND [CurrentPlayers] <= [MaxCapacity]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Team_Level",
                table: "Teams",
                sql: "[Level] IN ('beginner', 'intermediate', 'advanced')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Team_MaxCapacity",
                table: "Teams",
                sql: "[MaxCapacity] >= 10 AND [MaxCapacity] <= 30");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Team_Status",
                table: "Teams",
                sql: "[Status] IN ('active', 'inactive')");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams",
                column: "CoachId",
                principalTable: "Coaches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Coaches_CoachId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_AcademyId_BranchId_Name",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_CoachId",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_Level",
                table: "Teams");

            migrationBuilder.DropIndex(
                name: "IX_Teams_Season",
                table: "Teams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Team_CurrentPlayers",
                table: "Teams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Team_Level",
                table: "Teams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Team_MaxCapacity",
                table: "Teams");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Team_Status",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "CurrentPlayers",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "Formation",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "KitColor",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "MaxCapacity",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Teams");

            migrationBuilder.CreateIndex(
                name: "IX_Teams_AcademyId_Name",
                table: "Teams",
                columns: new[] { "AcademyId", "Name" });
        }
    }
}
