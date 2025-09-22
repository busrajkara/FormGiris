using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KutuphaneProje.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Turler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Uyeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kitaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Yazar = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Koken = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TurId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kitaplar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kitaplar_Turler_TurId",
                        column: x => x.TurId,
                        principalTable: "Turler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OduncAlimlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    KitapId = table.Column<int>(type: "int", nullable: false),
                    OduncTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OduncAlimlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OduncAlimlari_Kitaplar_KitapId",
                        column: x => x.KitapId,
                        principalTable: "Kitaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OduncAlimlari_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Turler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Dünya Klasikleri" },
                    { 2, "Fantastik" },
                    { 3, "Korku" },
                    { 4, "Bilim" },
                    { 5, "Tarih" }
                });

            migrationBuilder.InsertData(
                table: "Kitaplar",
                columns: new[] { "Id", "Ad", "Koken", "TurId", "Yazar" },
                values: new object[,]
                {
                    { 1, "Suç ve Ceza", "Rusya", 1, "Fyodor Dostoyevski" },
                    { 2, "Anna Karenina", "Rusya", 1, "Lev Tolstoy" },
                    { 3, "Yüzyıllık Yalnızlık", "Kolombiya", 1, "Gabriel García Márquez" },
                    { 4, "Kürk Mantolu Madonna", "Türkiye", 1, "Sabahattin Ali" },
                    { 5, "Tutunamayanlar", "Türkiye", 1, "Oğuz Atay" },
                    { 6, "Korku", "Avusturya", 1, "Stefan Zweig" },
                    { 7, "The Lord of the Rings", "İngiltere", 2, "J.R.R. Tolkien" },
                    { 8, "Harry Potter ve Felsefe Taşı", "İngiltere", 2, "J.K. Rowling" },
                    { 9, "A Game Of Thrones", "ABD", 2, "George R.R. Martin" },
                    { 10, "The Name Of the Wind", "ABD", 2, "Patrick Rothfuss" },
                    { 11, "Puslu Kıtalar Atlası", "Türkiye", 2, "İhsan Oktay Anar" },
                    { 12, "Varislerin Oyunu", "Hindistan", 2, "Shanbhag" },
                    { 13, "The Whisperer in Darkness", "ABD", 2, "H.P. Lovecraft" },
                    { 14, "Dracula", "İrlanda", 3, "Bram Stoker" },
                    { 15, "Frankenstein", "İngiltere", 3, "Mary Shelley" },
                    { 16, "The Shining", "ABD", 3, "Stephen King" },
                    { 17, "Kabus", "ABD", 3, "Dean Koontz" },
                    { 18, "The Haunting of Hill House", "ABD", 3, "Shirley Jackson" },
                    { 19, "Cosmos", "ABD", 4, "Carl Sagan" },
                    { 20, "The Gene", "ABD", 4, "Siddhartha Mukherjee" },
                    { 21, "Bilimle Sohbetler", "Almanya", 4, "Albert Einstein" },
                    { 22, "The Selfish Gene", "İngiltere", 4, "Richard Dawkins" },
                    { 23, "A Brief History Of Time", "İngiltere", 4, "Stephen Hawking" },
                    { 24, "Nutuk", "Türkiye", 5, "Mustafa Kemal Atatürk" },
                    { 25, "The Silk Roads", "İngiltere", 5, "Peter Frankopan" },
                    { 26, "Türk Medeniyeti Tarihi", "Türkiye", 5, "Osman Turan" },
                    { 27, "Tanrının Kırbacı Atilla", "Almanya", 5, "Franz Altheim" },
                    { 28, "Osman's Dream", "İngiltere", 5, "Caroline Finkel" },
                    { 29, "Cumhuriyetin Doğuşu", "Hollanda", 5, "Erik Jan Zürcher" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kitaplar_TurId",
                table: "Kitaplar",
                column: "TurId");

            migrationBuilder.CreateIndex(
                name: "IX_OduncAlimlari_KitapId",
                table: "OduncAlimlari",
                column: "KitapId");

            migrationBuilder.CreateIndex(
                name: "IX_OduncAlimlari_UyeId",
                table: "OduncAlimlari",
                column: "UyeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OduncAlimlari");

            migrationBuilder.DropTable(
                name: "Kitaplar");

            migrationBuilder.DropTable(
                name: "Uyeler");

            migrationBuilder.DropTable(
                name: "Turler");
        }
    }
}
