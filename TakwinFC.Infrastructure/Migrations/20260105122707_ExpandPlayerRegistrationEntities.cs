using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TakwinFC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpandPlayerRegistrationEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlayerGuardians_Players_PlayerId",
                table: "PlayerGuardians");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Players",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicPerformanceNotes",
                table: "Players",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Allergies",
                table: "Players",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BloodType",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChronicConditions",
                table: "Players",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContractUrl",
                table: "Players",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoctorNotes",
                table: "Players",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameArabic",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameEnglish",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "Players",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Height",
                table: "Players",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeAddress",
                table: "Players",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InjuriesHistory",
                table: "Players",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsuranceInformation",
                table: "Players",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameArabic",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameEnglish",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MedicalCertificateExpiryDate",
                table: "Players",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicalCertificateUrl",
                table: "Players",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Medications",
                table: "Players",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalId",
                table: "Players",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "Players",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                defaultValue: "Egyptian");

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Players",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlayerMobile",
                table: "Players",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreferredFoot",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredLanguage",
                table: "Players",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                defaultValue: "ar");

            migrationBuilder.AddColumn<string>(
                name: "PreviousClubs",
                table: "Players",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrimaryPosition",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationDate",
                table: "Players",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolName",
                table: "Players",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SecondaryPosition",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShirtSize",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShoeSize",
                table: "Players",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "Players",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "PlayerGuardians",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEmergencyContact",
                table: "PlayerGuardians",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RelationshipType",
                table: "PlayerGuardians",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeEnum",
                table: "Documents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlayerId",
                table: "Documents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Players_AcademyId_NationalId",
                table: "Players",
                columns: new[] { "AcademyId", "NationalId" },
                unique: true,
                filter: "[NationalId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Players_DateOfBirth",
                table: "Players",
                column: "DateOfBirth");

            migrationBuilder.CreateIndex(
                name: "IX_Players_PrimaryPosition",
                table: "Players",
                column: "PrimaryPosition");

            migrationBuilder.CreateIndex(
                name: "IX_Players_RegistrationDate",
                table: "Players",
                column: "RegistrationDate");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerGuardians_Email",
                table: "PlayerGuardians",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_PlayerId",
                table: "Documents",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_PlayerId_DocumentTypeEnum",
                table: "Documents",
                columns: new[] { "PlayerId", "DocumentTypeEnum" });

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Players_PlayerId",
                table: "Documents",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerGuardians_Players_PlayerId",
                table: "PlayerGuardians",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Players_PlayerId",
                table: "Documents");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerGuardians_Players_PlayerId",
                table: "PlayerGuardians");

            migrationBuilder.DropIndex(
                name: "IX_Players_AcademyId_NationalId",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Players_DateOfBirth",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Players_PrimaryPosition",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Players_RegistrationDate",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_PlayerGuardians_Email",
                table: "PlayerGuardians");

            migrationBuilder.DropIndex(
                name: "IX_Documents_PlayerId",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_Documents_PlayerId_DocumentTypeEnum",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "AcademicPerformanceNotes",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Allergies",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "BloodType",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ChronicConditions",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ContractUrl",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "District",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "DoctorNotes",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "FirstNameArabic",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "FirstNameEnglish",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "HomeAddress",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "InjuriesHistory",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "InsuranceInformation",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "LastNameArabic",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "LastNameEnglish",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "MedicalCertificateExpiryDate",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "MedicalCertificateUrl",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Medications",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "NationalId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PlayerMobile",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PreferredFoot",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PreferredLanguage",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PreviousClubs",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PrimaryPosition",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "RegistrationDate",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "SchoolName",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "SecondaryPosition",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ShirtSize",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "ShoeSize",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "PlayerGuardians");

            migrationBuilder.DropColumn(
                name: "IsEmergencyContact",
                table: "PlayerGuardians");

            migrationBuilder.DropColumn(
                name: "RelationshipType",
                table: "PlayerGuardians");

            migrationBuilder.DropColumn(
                name: "DocumentTypeEnum",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "PlayerId",
                table: "Documents");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Players",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerGuardians_Players_PlayerId",
                table: "PlayerGuardians",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "Id");
        }
    }
}
