using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TakwinFC.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addSubscriptionEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Academies_SubscriptionPlans_SubscriptionPlanId",
                table: "Academies");

            migrationBuilder.DropIndex(
                name: "IX_Academies_SubscriptionPlanId",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "SubscriptionEndDate",
                table: "Academies");

            migrationBuilder.DropColumn(
                name: "SubscriptionPlanId",
                table: "Academies");

            migrationBuilder.RenameColumn(
                name: "PlanName",
                table: "SubscriptionPlans",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "MonthlyPrice",
                table: "SubscriptionPlans",
                newName: "PriceYearly");

            migrationBuilder.RenameIndex(
                name: "IX_SubscriptionPlans_PlanName",
                table: "SubscriptionPlans",
                newName: "IX_SubscriptionPlans_Name");

            migrationBuilder.AddColumn<int>(
                name: "MaxCoaches",
                table: "SubscriptionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "SubscriptionPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "SubscriptionPlans",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "StorageGB",
                table: "SubscriptionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "SubscriptionPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false),
                    GracePeriodEndsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BillingCycle = table.Column<int>(type: "int", nullable: true),
                    AcademyId = table.Column<int>(type: "int", nullable: false),
                    SubscriptionPlanId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subscriptions_Academies_AcademyId",
                        column: x => x.AcademyId,
                        principalTable: "Academies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Subscriptions_SubscriptionPlans_SubscriptionPlanId",
                        column: x => x.SubscriptionPlanId,
                        principalTable: "SubscriptionPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionInvoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DownloadURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubscriptionId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionInvoices_Subscriptions_SubscriptionId",
                        column: x => x.SubscriptionId,
                        principalTable: "Subscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionInvoices_SubscriptionId",
                table: "SubscriptionInvoices",
                column: "SubscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_AcademyId",
                table: "Subscriptions",
                column: "AcademyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_SubscriptionPlanId",
                table: "Subscriptions",
                column: "SubscriptionPlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubscriptionInvoices");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropColumn(
                name: "MaxCoaches",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "StorageGB",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "SubscriptionPlans");

            migrationBuilder.RenameColumn(
                name: "PriceYearly",
                table: "SubscriptionPlans",
                newName: "MonthlyPrice");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "SubscriptionPlans",
                newName: "PlanName");

            migrationBuilder.RenameIndex(
                name: "IX_SubscriptionPlans_Name",
                table: "SubscriptionPlans",
                newName: "IX_SubscriptionPlans_PlanName");

            migrationBuilder.AddColumn<DateTime>(
                name: "SubscriptionEndDate",
                table: "Academies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubscriptionPlanId",
                table: "Academies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Academies_SubscriptionPlanId",
                table: "Academies",
                column: "SubscriptionPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Academies_SubscriptionPlans_SubscriptionPlanId",
                table: "Academies",
                column: "SubscriptionPlanId",
                principalTable: "SubscriptionPlans",
                principalColumn: "Id");
        }
    }
}
