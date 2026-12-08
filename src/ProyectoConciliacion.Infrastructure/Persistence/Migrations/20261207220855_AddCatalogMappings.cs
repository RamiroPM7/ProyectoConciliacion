using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoConciliacion.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    SourceSystem = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ExternalCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountMappings", x => x.Id);
                    table.CheckConstraint("CK_AccountMappings_SourceSystem", "[SourceSystem] IN ('Erp', 'Core', 'Cards')");
                    table.ForeignKey(
                        name: "FK_AccountMappings_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BranchMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchId = table.Column<int>(type: "int", nullable: false),
                    SourceSystem = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ExternalCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchMappings", x => x.Id);
                    table.CheckConstraint("CK_BranchMappings_SourceSystem", "[SourceSystem] IN ('Erp', 'Core', 'Cards')");
                    table.ForeignKey(
                        name: "FK_BranchMappings_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    SourceSystem = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ExternalCode = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentMappings", x => x.Id);
                    table.CheckConstraint("CK_DepartmentMappings_SourceSystem", "[SourceSystem] IN ('Erp', 'Core', 'Cards')");
                    table.ForeignKey(
                        name: "FK_DepartmentMappings_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_AccountId",
                table: "AccountMappings",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_SourceSystem_AccountId",
                table: "AccountMappings",
                columns: new[] { "SourceSystem", "AccountId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountMappings_SourceSystem_ExternalCode",
                table: "AccountMappings",
                columns: new[] { "SourceSystem", "ExternalCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BranchMappings_BranchId",
                table: "BranchMappings",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BranchMappings_SourceSystem_BranchId",
                table: "BranchMappings",
                columns: new[] { "SourceSystem", "BranchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BranchMappings_SourceSystem_ExternalCode",
                table: "BranchMappings",
                columns: new[] { "SourceSystem", "ExternalCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentMappings_DepartmentId",
                table: "DepartmentMappings",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentMappings_SourceSystem_DepartmentId",
                table: "DepartmentMappings",
                columns: new[] { "SourceSystem", "DepartmentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentMappings_SourceSystem_ExternalCode",
                table: "DepartmentMappings",
                columns: new[] { "SourceSystem", "ExternalCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountMappings");

            migrationBuilder.DropTable(
                name: "BranchMappings");

            migrationBuilder.DropTable(
                name: "DepartmentMappings");
        }
    }
}
