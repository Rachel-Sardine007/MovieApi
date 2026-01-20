using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "directors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_directors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DirectorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_movies_directors_DirectorId",
                        column: x => x.DirectorId,
                        principalTable: "directors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "directors",
                columns: new[] { "Id", "Name", "Nationality" },
                values: new object[,]
                {
                    { 1, "Jim Henson, Frank Oz", "American" },
                    { 2, "The Wachowski Brothers", "American" },
                    { 3, "Guillermo del Toro", "Mexican" },
                    { 4, "Wolfgang Petersen", "German" },
                    { 5, "Ridley Scott", "British" }
                });

            migrationBuilder.InsertData(
                table: "movies",
                columns: new[] { "Id", "Description", "DirectorId", "Title" },
                values: new object[,]
                {
                    { 1, "The last of the Gelflings...", 1, "The Dark Crystal" },
                    { 2, "A hacker named Neo discovers...", 2, "The Matrix" },
                    { 3, "In the falangist Spain of 1944...", 3, "Pan's Labyrinth" },
                    { 4, "A young boy becomes trapped in a book...", 4, "The NeverEnding Story" },
                    { 5, "In a dystopian Los Angeles...", 5, "Blade Runner" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_movies_DirectorId",
                table: "movies",
                column: "DirectorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "movies");

            migrationBuilder.DropTable(
                name: "directors");
        }
    }
}
