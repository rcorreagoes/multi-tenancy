using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MultiTenancy.Infrastructure.Global.Migrations;

/// <inheritdoc />
public partial class _20261231180749_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "empresa",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_empresa", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "usuario",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                senha_hash = table.Column<string>(type: "text", nullable: false),
                empresa_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_usuario", x => x.id);
                table.ForeignKey(
                    name: "FK_usuario_empresa_empresa_id",
                    column: x => x.empresa_id,
                    principalTable: "empresa",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_empresa_nome",
            table: "empresa",
            column: "nome",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_usuario_email",
            table: "usuario",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_usuario_empresa_id",
            table: "usuario",
            column: "empresa_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "usuario");

        migrationBuilder.DropTable(
            name: "empresa");
    }
}
