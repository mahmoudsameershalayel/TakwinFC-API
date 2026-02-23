using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TakwinFC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addFieldsToAcademy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NeedsProfileCompletion",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ProfileCompletionStep",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "About",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Achievements",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommercialRegistration",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facilities",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FoundedYear",
                table: "Academies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "Academies",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "Academies",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumbers",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SocialMedia",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingPhilosophy",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Academies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NeedsProfileCompletion",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProfileCompletionStep",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "About",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Achievements",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "CommercialRegistration",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "District",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Facilities",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "FoundedYear",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "PhoneNumbers",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "PrimaryColor",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "SocialMedia",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "TrainingPhilosophy",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Academies");
        }
    }
}
