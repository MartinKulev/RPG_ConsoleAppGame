using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RPG_Console_App_Game.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Archers",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TimeOfCreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Race = table.Column<string>(type: "text", nullable: false),
                    Symbol = table.Column<char>(type: "character(1)", nullable: false),
                    StrengthPoints = table.Column<int>(type: "integer", nullable: false),
                    IntelligencePoints = table.Column<int>(type: "integer", nullable: false),
                    AgilityPoints = table.Column<int>(type: "integer", nullable: false),
                    Health = table.Column<int>(type: "integer", nullable: false),
                    Mana = table.Column<int>(type: "integer", nullable: false),
                    Damage = table.Column<int>(type: "integer", nullable: false),
                    Range = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Mages",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TimeOfCreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Race = table.Column<string>(type: "text", nullable: false),
                    Symbol = table.Column<char>(type: "character(1)", nullable: false),
                    StrengthPoints = table.Column<int>(type: "integer", nullable: false),
                    IntelligencePoints = table.Column<int>(type: "integer", nullable: false),
                    AgilityPoints = table.Column<int>(type: "integer", nullable: false),
                    Health = table.Column<int>(type: "integer", nullable: false),
                    Mana = table.Column<int>(type: "integer", nullable: false),
                    Damage = table.Column<int>(type: "integer", nullable: false),
                    Range = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mages", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Warriors",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TimeOfCreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Race = table.Column<string>(type: "text", nullable: false),
                    Symbol = table.Column<char>(type: "character(1)", nullable: false),
                    StrengthPoints = table.Column<int>(type: "integer", nullable: false),
                    IntelligencePoints = table.Column<int>(type: "integer", nullable: false),
                    AgilityPoints = table.Column<int>(type: "integer", nullable: false),
                    Health = table.Column<int>(type: "integer", nullable: false),
                    Mana = table.Column<int>(type: "integer", nullable: false),
                    Damage = table.Column<int>(type: "integer", nullable: false),
                    Range = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warriors", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archers");

            migrationBuilder.DropTable(
                name: "Mages");

            migrationBuilder.DropTable(
                name: "Warriors");
        }
    }
}
