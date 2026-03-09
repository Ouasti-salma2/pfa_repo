using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace pfa__.net.Migrations
{
    /// <inheritdoc />
    public partial class LinkConditionToRegle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nom",
                table: "piece",
                newName: "nom");

            migrationBuilder.RenameColumn(
                name: "Id_Piece",
                table: "piece",
                newName: "id_piece");

            migrationBuilder.RenameColumn(
                name: "Id_User",
                table: "piece",
                newName: "type_id");

            migrationBuilder.AddColumn<int>(
                name: "id",
                table: "piece",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "type_id",
                table: "equipement",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "equipement_type",
                columns: table => new
                {
                    id_type = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    icon = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_equipement_type", x => x.id_type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "piece_type",
                columns: table => new
                {
                    id_type = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    icon = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_piece_type", x => x.id_type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "regle",
                columns: table => new
                {
                    id_regle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    dateRegle = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    heureDebut = table.Column<string>(type: "varchar(10)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    heureFin = table.Column<string>(type: "varchar(10)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    id_equipement = table.Column<int>(type: "int", nullable: false),
                    chaque_jour = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regle", x => x.id_regle);
                    table.ForeignKey(
                        name: "FK_regle_equipement_id_equipement",
                        column: x => x.id_equipement,
                        principalTable: "equipement",
                        principalColumn: "Id_Equipement",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "condition_historique",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    id_regle = table.Column<int>(type: "int", nullable: false),
                    valeur = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_heure = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EquipementId_Equipement = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_condition_historique", x => x.id);
                    table.ForeignKey(
                        name: "FK_condition_historique_equipement_EquipementId_Equipement",
                        column: x => x.EquipementId_Equipement,
                        principalTable: "equipement",
                        principalColumn: "Id_Equipement");
                    table.ForeignKey(
                        name: "FK_condition_historique_regle_id_regle",
                        column: x => x.id_regle,
                        principalTable: "regle",
                        principalColumn: "id_regle",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_piece_type_id",
                table: "piece",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_equipement_type_id",
                table: "equipement",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "IX_condition_historique_EquipementId_Equipement",
                table: "condition_historique",
                column: "EquipementId_Equipement");

            migrationBuilder.CreateIndex(
                name: "IX_condition_historique_id_regle",
                table: "condition_historique",
                column: "id_regle");

            migrationBuilder.CreateIndex(
                name: "IX_regle_id_equipement",
                table: "regle",
                column: "id_equipement");

            migrationBuilder.AddForeignKey(
                name: "FK_equipement_equipement_type_type_id",
                table: "equipement",
                column: "type_id",
                principalTable: "equipement_type",
                principalColumn: "id_type",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_piece_piece_type_type_id",
                table: "piece",
                column: "type_id",
                principalTable: "piece_type",
                principalColumn: "id_type",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_equipement_equipement_type_type_id",
                table: "equipement");

            migrationBuilder.DropForeignKey(
                name: "FK_piece_piece_type_type_id",
                table: "piece");

            migrationBuilder.DropTable(
                name: "condition_historique");

            migrationBuilder.DropTable(
                name: "equipement_type");

            migrationBuilder.DropTable(
                name: "piece_type");

            migrationBuilder.DropTable(
                name: "regle");

            migrationBuilder.DropIndex(
                name: "IX_piece_type_id",
                table: "piece");

            migrationBuilder.DropIndex(
                name: "IX_equipement_type_id",
                table: "equipement");

            migrationBuilder.DropColumn(
                name: "id",
                table: "piece");

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "equipement");

            migrationBuilder.RenameColumn(
                name: "nom",
                table: "piece",
                newName: "Nom");

            migrationBuilder.RenameColumn(
                name: "id_piece",
                table: "piece",
                newName: "Id_Piece");

            migrationBuilder.RenameColumn(
                name: "type_id",
                table: "piece",
                newName: "Id_User");
        }
    }
}
