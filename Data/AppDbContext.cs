using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book>        Books        { get; set; }
    public DbSet<Member>      Members      { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Books ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Book>(e =>
        {
            e.HasKey(b => b.BookId);

            e.Property(b => b.RemainingCopies)
             .HasComputedColumnSql("[TotalCopies] - [IssuedCopies]", stored: true);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Books_IssuedCopies",            "[IssuedCopies] <= [TotalCopies]");
                t.HasCheckConstraint("CK_Books_TotalCopies_NonNegative", "[TotalCopies] >= 0");
                t.HasCheckConstraint("CK_Books_IssuedCopies_NonNeg",     "[IssuedCopies] >= 0");
            });
        });

        // ── Members ───────────────────────────────────────────────────────
        modelBuilder.Entity<Member>(e =>
        {
            e.HasKey(m => m.MemberId);
            e.HasIndex(m => m.SeatNumber).IsUnique();
        });

        // ── Transactions ──────────────────────────────────────────────────
        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.TransactionId);

            e.HasOne(t => t.Book).WithMany(b => b.Transactions)
             .HasForeignKey(t => t.BookId).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Member).WithMany(m => m.Transactions)
             .HasForeignKey(t => t.MemberId).OnDelete(DeleteBehavior.Restrict);
        });

        // ── Reservations ──────────────────────────────────────────────────
        modelBuilder.Entity<Reservation>(e =>
        {
            e.HasKey(r => r.ReservationId);

            e.HasOne(r => r.Book).WithMany(b => b.Reservations)
             .HasForeignKey(r => r.BookId).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Member).WithMany(m => m.Reservations)
             .HasForeignKey(r => r.MemberId).OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    // ─────────────────────────────────────────────────────────────────────
    private static void SeedData(ModelBuilder mb)
    {
        var dt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // ── 45 Books ──────────────────────────────────────────────────────
        mb.Entity<Book>().HasData(
            // ── Classic Literature ──────────────────────────────────
            B(1,  "The Great Gatsby",              "F. Scott Fitzgerald", "Classic Literature",  "Fiction",            "978-0743273565", 5),
            B(2,  "To Kill a Mockingbird",          "Harper Lee",          "Classic Literature",  "Fiction",            "978-0446310789", 3),
            B(3,  "1984",                           "George Orwell",       "Classic Literature",  "Dystopian",          "978-0451524935", 4),
            B(4,  "Animal Farm",                    "George Orwell",       "Classic Literature",  "Political Satire",   "978-0451526342", 4),
            B(5,  "Brave New World",                "Aldous Huxley",       "Classic Literature",  "Dystopian",          "978-0060850524", 3),
            B(6,  "The Catcher in the Rye",         "J.D. Salinger",       "Classic Literature",  "Fiction",            "978-0316769174", 3),
            B(7,  "Lord of the Flies",              "William Golding",     "Classic Literature",  "Fiction",            "978-0399501487", 4),
            B(8,  "Of Mice and Men",                "John Steinbeck",      "Classic Literature",  "Fiction",            "978-0140177398", 3),

            // ── Fantasy & Adventure ─────────────────────────────────
            B(9,  "The Hobbit",                     "J.R.R. Tolkien",      "Fantasy",             "Fantasy",            "978-0345339683", 8),
            B(10, "The Fellowship of the Ring",     "J.R.R. Tolkien",      "Fantasy",             "Fantasy",            "978-0618574940", 5),
            B(11, "Harry Potter and the Sorcerer's Stone","J.K. Rowling",  "Fantasy",             "Fantasy",            "978-0590353427", 6),
            B(12, "The Chronicles of Narnia",       "C.S. Lewis",          "Fantasy",             "Fantasy",            "978-0066238500", 4),
            B(13, "Dune",                           "Frank Herbert",       "Science Fiction",     "Science Fiction",    "978-0441013593", 4),
            B(14, "Ender's Game",                   "Orson Scott Card",    "Science Fiction",     "Science Fiction",    "978-0812550702", 4),

            // ── Mystery & Thriller ──────────────────────────────────
            B(15, "The Girl with the Dragon Tattoo","Stieg Larsson",       "Mystery",             "Thriller",           "978-0307949486", 3),
            B(16, "Gone Girl",                      "Gillian Flynn",       "Mystery",             "Thriller",           "978-0307588371", 3),
            B(17, "And Then There Were None",       "Agatha Christie",     "Mystery",             "Mystery",            "978-0312330873", 4),
            B(18, "The Da Vinci Code",              "Dan Brown",           "Mystery",             "Thriller",           "978-0307474278", 5),
            B(19, "Big Little Lies",                "Liane Moriarty",      "Mystery",             "Crime",              "978-0425274866", 3),

            // ── Biography & History ─────────────────────────────────
            B(20, "Sapiens: A Brief History of Humankind","Yuval Noah Harari","History",          "History",            "978-0062316097", 5),
            B(21, "The Diary of a Young Girl",      "Anne Frank",          "Biography",           "Biography",          "978-0553296983", 4),
            B(22, "Steve Jobs",                     "Walter Isaacson",     "Biography",           "Biography",          "978-1451648539", 3),
            B(23, "Educated",                       "Tara Westover",       "Biography",           "Biography",          "978-0399590504", 3),
            B(24, "The Autobiography of Malcolm X", "Malcolm X",           "Biography",           "Biography",          "978-0345350688", 3),

            // ── Psychology & Self-Help ──────────────────────────────
            B(25, "Thinking, Fast and Slow",        "Daniel Kahneman",     "Psychology",          "Psychology",         "978-0374533557", 4),
            B(26, "The Power of Habit",             "Charles Duhigg",      "Self Help",           "Self Help",          "978-0812981605", 4),
            B(27, "Atomic Habits",                  "James Clear",         "Self Help",           "Self Help",          "978-0735211292", 6),
            B(28, "Man's Search for Meaning",       "Viktor E. Frankl",    "Psychology",          "Psychology",         "978-0807014271", 4),
            B(29, "How to Win Friends & Influence People","Dale Carnegie",  "Self Help",           "Self Help",          "978-0671027032", 5),

            // ── Business & Economics ────────────────────────────────
            B(30, "Rich Dad Poor Dad",              "Robert T. Kiyosaki",  "Business",            "Business",           "978-1612680194", 5),
            B(31, "The Lean Startup",               "Eric Ries",           "Business",            "Business",           "978-0307887894", 4),
            B(32, "Zero to One",                    "Peter Thiel",         "Business",            "Business",           "978-0804139021", 3),
            B(33, "Good to Great",                  "Jim Collins",         "Business",            "Business",           "978-0066620992", 3),

            // ── Technology & Programming ────────────────────────────
            B(34, "Clean Code",                     "Robert C. Martin",    "Technology",          "Programming",        "978-0132350884", 6),
            B(35, "The Pragmatic Programmer",       "Andrew Hunt",         "Technology",          "Programming",        "978-0135957059", 5),
            B(36, "Design Patterns",                "Gang of Four",        "Technology",          "Computer Science",   "978-0201633610", 4),
            B(37, "Introduction to Algorithms",     "Cormen et al.",       "Technology",          "Computer Science",   "978-0262033848", 4),
            B(38, "Artificial Intelligence: A Modern Approach","Stuart Russell","Technology",      "Artificial Intelligence","978-0134610993",3),
            B(39, "Deep Learning",                  "Ian Goodfellow",      "Technology",          "Artificial Intelligence","978-0262035613",3),
            B(40, "Python Crash Course",            "Eric Matthes",        "Technology",          "Programming",        "978-1593279288", 5),
            B(41, "The Data Science Handbook",      "Carl Shan et al.",    "Technology",          "Data Science",       "978-0692434871", 3),

            // ── Mathematics & Philosophy ────────────────────────────
            B(42, "A Brief History of Time",        "Stephen Hawking",     "Science",             "Mathematics",        "978-0553380163", 4),
            B(43, "The Republic",                   "Plato",               "Philosophy",          "Philosophy",         "978-0872201361", 3),
            B(44, "Meditations",                    "Marcus Aurelius",     "Philosophy",          "Philosophy",         "978-0812968255", 4),
            B(45, "Crime and Punishment",           "Fyodor Dostoevsky",   "Classic Literature",  "Crime",              "978-0143058144", 3)
        );

        // ── 4 Members ─────────────────────────────────────────────────────
        // BCrypt hash of "password123" (work-factor 11, verified)
        const string h = "$2a$11$M3WP4IpySeSvTEwRKYdgQ.wTHijCDfo7f8mm/2yAg6Fn//3Qi3tVi";

        mb.Entity<Member>().HasData(
            new Member
            {
                MemberId=1, SeatNumber="EB25210106039", Name="Kazim Hussain",
                Password=h, Role="Admin",
                Email="kazim.hussain@gmail.com", Phone="0315-4672208", CreatedAt=dt
            },
            new Member
            {
                MemberId=2, SeatNumber="EB25210106047", Name="Masab Suhaib",
                Password=h, Role="Student",
                Email="masab.suhaib@gmail.com",  Phone="0317-0276184", CreatedAt=dt
            },
            new Member
            {
                MemberId=3, SeatNumber="EB25210106019", Name="Asad Aftab Ahmed",
                Password=h, Role="Student",
                Email="asad.aftab@hotmail.com",  Phone="0349-3385140", CreatedAt=dt
            },
            new Member
            {
                MemberId=4, SeatNumber="EB25210106094", Name="Muhammad Usman Asad",
                Password=h, Role="Student",
                Email="usman.asad@gmail.com",    Phone="0336-3670631", CreatedAt=dt
            }
        );
    }

    // ── Convenience factory for seed books ───────────────────────────────
    private static Book B(int id, string name, string author,
                           string category, string genre,
                           string isbn, int copies)
        => new Book
        {
            BookId       = id,
            BookName     = name,
            Author       = author,
            Category     = category,
            Genre        = genre,
            ISBN         = isbn,
            TotalCopies  = copies,
            IssuedCopies = 0,
            CreatedAt    = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
}
