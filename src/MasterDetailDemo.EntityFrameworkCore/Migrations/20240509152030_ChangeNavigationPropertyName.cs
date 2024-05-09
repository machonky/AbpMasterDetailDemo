using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MasterDetailDemo.Migrations
{
    /// <inheritdoc />
    public partial class ChangeNavigationPropertyName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetailEntities_MasterEntities_MasterEntityId",
                table: "DetailEntities");

            migrationBuilder.DropIndex(
                name: "IX_DetailEntities_MasterEntityId",
                table: "DetailEntities");

            migrationBuilder.DropColumn(
                name: "MasterEntityId",
                table: "DetailEntities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MasterEntityId",
                table: "DetailEntities",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_DetailEntities_MasterEntityId",
                table: "DetailEntities",
                column: "MasterEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailEntities_MasterEntities_MasterEntityId",
                table: "DetailEntities",
                column: "MasterEntityId",
                principalTable: "MasterEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
