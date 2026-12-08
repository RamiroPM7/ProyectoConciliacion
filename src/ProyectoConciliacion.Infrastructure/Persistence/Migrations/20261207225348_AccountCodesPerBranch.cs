using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoConciliacion.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AccountCodesPerBranch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountMappings_Accounts_AccountId",
                table: "AccountMappings");

            migrationBuilder.DropIndex(
                name: "IX_AccountMappings_AccountId",
                table: "AccountMappings");

            migrationBuilder.DropIndex(
                name: "IX_AccountMappings_SourceSystem_ExternalCode",
                table: "AccountMappings");

            migrationBuilder.AddColumn<int>(
                name: "BranchId",
                table: "AccountMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Accounts_Id_BranchId",
                table: "Accounts",
                columns: new[] { "Id", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_AccountId_BranchId",
                table: "AccountMappings",
                columns: new[] { "AccountId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_SourceSystem_BranchId_ExternalCode",
                table: "AccountMappings",
                columns: new[] { "SourceSystem", "BranchId", "ExternalCode" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountMappings_Accounts_AccountId_BranchId",
                table: "AccountMappings",
                columns: new[] { "AccountId", "BranchId" },
                principalTable: "Accounts",
                principalColumns: new[] { "Id", "BranchId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountMappings_Accounts_AccountId_BranchId",
                table: "AccountMappings");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Accounts_Id_BranchId",
                table: "Accounts");

            migrationBuilder.DropIndex(
                name: "IX_AccountMappings_AccountId_BranchId",
                table: "AccountMappings");

            migrationBuilder.DropIndex(
                name: "IX_AccountMappings_SourceSystem_BranchId_ExternalCode",
                table: "AccountMappings");

            migrationBuilder.DropColumn(
                name: "BranchId",
                table: "AccountMappings");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_AccountId",
                table: "AccountMappings",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_SourceSystem_ExternalCode",
                table: "AccountMappings",
                columns: new[] { "SourceSystem", "ExternalCode" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountMappings_Accounts_AccountId",
                table: "AccountMappings",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
