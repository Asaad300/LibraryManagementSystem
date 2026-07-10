using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Books ────────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookName        = table.Column<string>(maxLength: 300, nullable: false),
                    Author          = table.Column<string>(maxLength: 200, nullable: false),
                    Category        = table.Column<string>(maxLength: 100, nullable: true),
                    ISBN            = table.Column<string>(maxLength: 30,  nullable: true),
                    TotalCopies     = table.Column<int>(nullable: false, defaultValue: 0),
                    IssuedCopies    = table.Column<int>(nullable: false, defaultValue: 0),
                    RemainingCopies = table.Column<int>(nullable: false,
                        computedColumnSql: "[TotalCopies] - [IssuedCopies]", stored: true),
                    LastIssuedTo    = table.Column<string>(maxLength: 150, nullable: true),
                    CreatedAt       = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BookId);
                    table.CheckConstraint("CK_Books_IssuedCopies",             "[IssuedCopies] <= [TotalCopies]");
                    table.CheckConstraint("CK_Books_TotalCopies_NonNegative",  "[TotalCopies] >= 0");
                    table.CheckConstraint("CK_Books_IssuedCopies_NonNegative", "[IssuedCopies] >= 0");
                });

            // ── Members ──────────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MemberId   = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeatNumber = table.Column<string>(maxLength: 50,  nullable: false),
                    Name       = table.Column<string>(maxLength: 150, nullable: false),
                    Password   = table.Column<string>(maxLength: 300, nullable: false),
                    Email      = table.Column<string>(maxLength: 200, nullable: true),
                    Phone      = table.Column<string>(maxLength: 30,  nullable: true),
                    CreatedAt  = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.MemberId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Members_SeatNumber",
                table: "Members",
                column: "SeatNumber",
                unique: true);

            // ── Transactions ─────────────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    TransactionId   = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId          = table.Column<int>(nullable: false),
                    MemberId        = table.Column<int>(nullable: false),
                    Action          = table.Column<string>(maxLength: 10, nullable: false),
                    TransactionDate = table.Column<DateTime>(nullable: false),
                    IsReturned      = table.Column<bool>(nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_Transactions_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "MemberId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BookId",
                table: "Transactions",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_MemberId",
                table: "Transactions",
                column: "MemberId");

            // ── Seed Books ───────────────────────────────────────────────
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId","BookName","Author","Category","ISBN","TotalCopies","IssuedCopies","CreatedAt" },
                values: new object[,]
                {
                    { 1, "The Great Gatsby",        "F. Scott Fitzgerald", "Fiction",    "978-0743273565", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 2, "To Kill a Mockingbird",   "Harper Lee",          "Fiction",    "978-0446310789", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 3, "1984",                    "George Orwell",       "Dystopian",  "978-0451524935", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 4, "Clean Code",              "Robert C. Martin",    "Technology", "978-0132350884", 6, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 5, "The Hobbit",              "J.R.R. Tolkien",      "Fantasy",    "978-0345339683", 8, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) }
                });

            // ── Seed Members (password = "password123", BCrypt hash work factor 11, verified) ───
            // Hash: $2a$11$M3WP4IpySeSvTEwRKYdgQ.wTHijCDfo7f8mm/2yAg6Fn//3Qi3tVi
            const string hash = "$2a$11$M3WP4IpySeSvTEwRKYdgQ.wTHijCDfo7f8mm/2yAg6Fn//3Qi3tVi";
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberId","SeatNumber","Name","Password","Email","Phone","CreatedAt" },
                values: new object[,]
                {
                    { 1, "EB25210106039", "Kazim Hussain",        hash, "kazim.hussain@gmail.com", "0315-4672208", new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 2, "EB25210106047", "Masab Suhaib",         hash, "masab.suhaib@gmail.com",  "0317-0276184", new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 3, "EB25210106019", "Asad Aftab Ahmed",     hash, "asad.aftab@hotmail.com",  "0349-3385140", new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 4, "EB25210106094", "Muhammad Usman Asad",  hash, "usman.asad@gmail.com",    "0336-3670631", new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Transactions");
            migrationBuilder.DropTable(name: "Books");
            migrationBuilder.DropTable(name: "Members");
        }
    }
}
