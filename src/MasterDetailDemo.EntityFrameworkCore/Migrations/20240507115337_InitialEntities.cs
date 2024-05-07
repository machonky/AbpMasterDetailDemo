using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterDetailDemo.Migrations
{
    /// <inheritdoc />
    public partial class InitialEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    ExtraProperties = table.Column<string>(type: "text", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DetailEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    MasterId = table.Column<Guid>(type: "uuid", nullable: false),
                    MasterEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailEntities_MasterEntities_MasterEntityId",
                        column: x => x.MasterEntityId,
                        principalTable: "MasterEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetailEntities_MasterEntities_MasterId",
                        column: x => x.MasterId,
                        principalTable: "MasterEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetailEntities_MasterEntityId",
                table: "DetailEntities",
                column: "MasterEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_DetailEntities_MasterId",
                table: "DetailEntities",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_DetailEntities_TenantId",
                table: "DetailEntities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterEntities_TenantId",
                table: "MasterEntities",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailEntities");

            migrationBuilder.DropTable(
                name: "MasterEntities");
        }
    }
}
