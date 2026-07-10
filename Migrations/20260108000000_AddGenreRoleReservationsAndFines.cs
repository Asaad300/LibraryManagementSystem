using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddGenreRoleReservationsAndFines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── 1. Genre column on Books ──────────────────────────────────
            migrationBuilder.AddColumn<string>(
                name: "Genre",
                table: "Books",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            // ── 2. Role column on Members ─────────────────────────────────
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Members",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Student");

            // ── 3. DueDate + LateFine columns on Transactions ─────────────
            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Transactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LateFine",
                table: "Transactions",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            // ── 4. Reservations table ─────────────────────────────────────
            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId     = table.Column<int>(type: "int", nullable: false),
                    MemberId   = table.Column<int>(type: "int", nullable: false),
                    ReservedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status     = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false,
                                     defaultValue: "Pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_Reservations_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BookId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "MemberId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_BookId",
                table: "Reservations",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_MemberId",
                table: "Reservations",
                column: "MemberId");

            // ── 5. Patch existing seed books to add Genre ─────────────────
            migrationBuilder.Sql("UPDATE Books SET Genre = 'Fiction'              WHERE BookId = 1");
            migrationBuilder.Sql("UPDATE Books SET Genre = 'Fiction'              WHERE BookId = 2");
            migrationBuilder.Sql("UPDATE Books SET Genre = 'Dystopian'            WHERE BookId = 3");
            migrationBuilder.Sql("UPDATE Books SET Genre = 'Programming'          WHERE BookId = 4");
            migrationBuilder.Sql("UPDATE Books SET Genre = 'Fantasy'              WHERE BookId = 5");

            // ── 6. Patch existing seed members to add Role ────────────────
            migrationBuilder.Sql("UPDATE Members SET Role = 'Admin'   WHERE MemberId = 1");
            migrationBuilder.Sql("UPDATE Members SET Role = 'Student' WHERE MemberId IN (2,3,4)");

            // ── 7. Insert the remaining 40 seed books ─────────────────────
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId","BookName","Author","Category","Genre","ISBN","TotalCopies","IssuedCopies","CreatedAt" },
                values: new object[,]
                {
                    {  6, "Animal Farm",                    "George Orwell",        "Classic Literature",  "Political Satire",     "978-0451526342", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    {  7, "Brave New World",                "Aldous Huxley",        "Classic Literature",  "Dystopian",            "978-0060850524", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    {  8, "The Catcher in the Rye",         "J.D. Salinger",        "Classic Literature",  "Fiction",              "978-0316769174", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    {  9, "Lord of the Flies",              "William Golding",      "Classic Literature",  "Fiction",              "978-0399501487", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 10, "Of Mice and Men",                "John Steinbeck",       "Classic Literature",  "Fiction",              "978-0140177398", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 11, "The Fellowship of the Ring",     "J.R.R. Tolkien",       "Fantasy",             "Fantasy",              "978-0618574940", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 12, "Harry Potter and the Sorcerer's Stone","J.K. Rowling",   "Fantasy",             "Fantasy",              "978-0590353427", 6, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 13, "The Chronicles of Narnia",       "C.S. Lewis",           "Fantasy",             "Fantasy",              "978-0066238500", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 14, "Dune",                           "Frank Herbert",        "Science Fiction",     "Science Fiction",      "978-0441013593", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 15, "Ender's Game",                   "Orson Scott Card",     "Science Fiction",     "Science Fiction",      "978-0812550702", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 16, "The Girl with the Dragon Tattoo","Stieg Larsson",        "Mystery",             "Thriller",             "978-0307949486", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 17, "Gone Girl",                      "Gillian Flynn",        "Mystery",             "Thriller",             "978-0307588371", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 18, "And Then There Were None",       "Agatha Christie",      "Mystery",             "Mystery",              "978-0312330873", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 19, "The Da Vinci Code",              "Dan Brown",            "Mystery",             "Thriller",             "978-0307474278", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 20, "Big Little Lies",                "Liane Moriarty",       "Mystery",             "Crime",                "978-0425274866", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 21, "Sapiens: A Brief History of Humankind","Yuval Noah Harari","History",           "History",              "978-0062316097", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 22, "The Diary of a Young Girl",      "Anne Frank",           "Biography",           "Biography",            "978-0553296983", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 23, "Steve Jobs",                     "Walter Isaacson",      "Biography",           "Biography",            "978-1451648539", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 24, "Educated",                       "Tara Westover",        "Biography",           "Biography",            "978-0399590504", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 25, "The Autobiography of Malcolm X", "Malcolm X",            "Biography",           "Biography",            "978-0345350688", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 26, "Thinking, Fast and Slow",        "Daniel Kahneman",      "Psychology",          "Psychology",           "978-0374533557", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 27, "The Power of Habit",             "Charles Duhigg",       "Self Help",           "Self Help",            "978-0812981605", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 28, "Atomic Habits",                  "James Clear",          "Self Help",           "Self Help",            "978-0735211292", 6, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 29, "Man's Search for Meaning",       "Viktor E. Frankl",     "Psychology",          "Psychology",           "978-0807014271", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 30, "How to Win Friends & Influence People","Dale Carnegie",  "Self Help",           "Self Help",            "978-0671027032", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 31, "Rich Dad Poor Dad",              "Robert T. Kiyosaki",   "Business",            "Business",             "978-1612680194", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 32, "The Lean Startup",               "Eric Ries",            "Business",            "Business",             "978-0307887894", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 33, "Zero to One",                    "Peter Thiel",          "Business",            "Business",             "978-0804139021", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 34, "Good to Great",                  "Jim Collins",          "Business",            "Business",             "978-0066620992", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 35, "The Pragmatic Programmer",       "Andrew Hunt",          "Technology",          "Programming",          "978-0135957059", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 36, "Design Patterns",                "Gang of Four",         "Technology",          "Computer Science",     "978-0201633610", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 37, "Introduction to Algorithms",     "Cormen et al.",        "Technology",          "Computer Science",     "978-0262033848", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 38, "Artificial Intelligence: A Modern Approach","Stuart Russell","Technology",       "Artificial Intelligence","978-0134610993",3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 39, "Deep Learning",                  "Ian Goodfellow",       "Technology",          "Artificial Intelligence","978-0262035613",3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 40, "Python Crash Course",            "Eric Matthes",         "Technology",          "Programming",          "978-1593279288", 5, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 41, "The Data Science Handbook",      "Carl Shan et al.",     "Technology",          "Data Science",         "978-0692434871", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 42, "A Brief History of Time",        "Stephen Hawking",      "Science",             "Mathematics",          "978-0553380163", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 43, "The Republic",                   "Plato",                "Philosophy",          "Philosophy",           "978-0872201361", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 44, "Meditations",                    "Marcus Aurelius",      "Philosophy",          "Philosophy",           "978-0812968255", 4, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) },
                    { 45, "Crime and Punishment",           "Fyodor Dostoevsky",    "Classic Literature",  "Crime",                "978-0143058144", 3, 0, new DateTime(2026,1,1,0,0,0,DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Reservations");

            migrationBuilder.DropColumn(name: "DueDate",   table: "Transactions");
            migrationBuilder.DropColumn(name: "LateFine",  table: "Transactions");
            migrationBuilder.DropColumn(name: "Role",      table: "Members");
            migrationBuilder.DropColumn(name: "Genre",     table: "Books");

            // Remove the extra 40 seed books added in this migration
            migrationBuilder.DeleteData(table: "Books",
                keyColumn: "BookId",
                keyValues: new object[]
                {
                     6,  7,  8,  9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20,
                    21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35,
                    36, 37, 38, 39, 40, 41, 42, 43, 44, 45
                });
        }
    }
}
