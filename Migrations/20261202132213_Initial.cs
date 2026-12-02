using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VinylCollective.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Albums",
                columns: table => new
                {
                    AlbumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Albums", x => x.AlbumId);
                    table.ForeignKey(
                        name: "FK_Albums_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Name" },
                values: new object[,]
                {
                    { 1, "Vinyl Albums" },
                    { 2, "Second Hand" },
                    { 3, "Antique" },
                    { 4, "Exclusive" },
                    { 5, "Signed" }
                });

            migrationBuilder.InsertData(
                table: "Albums",
                columns: new[] { "AlbumId", "CategoryId", "ImageUrl", "Price", "Title" },
                values: new object[,]
                {
                    { 1, 3, "/images/store/image1.png", 148.99m, "Ghibli Jazz Live: All That Jazz" },
                    { 2, 1, "/images/store/image2.png", 34.99m, "Eternal Sunshine Deluxe 2LP" },
                    { 3, 4, "/images/store/image5.png", 89.99m, "Coldplay Music of the Spheres" },
                    { 4, 4, "/images/store/image6.png", 89.99m, "Yellow Submarine LP" },
                    { 5, 5, "/images/store/image9.png", 599.00m, "Brat" },
                    { 6, 4, "/images/store/image14.png", 79.99m, "SZA SOS Deluxe Edition" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Albums_CategoryId",
                table: "Albums",
                column: "CategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Albums");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
