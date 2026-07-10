using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementations;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _db;
    public BookRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Book>> GetAllAsync()
        => await _db.Books.AsNoTracking().ToListAsync();

    public async Task<Book?> GetByIdAsync(int bookId)
        => await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == bookId);

    public async Task<IEnumerable<Book>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetAllAsync();

        var q = query.Trim().ToLower();
        return await _db.Books.AsNoTracking()
            .Where(b => b.BookName.ToLower().Contains(q)
                     || b.Author.ToLower().Contains(q)
                     || (b.ISBN     != null && b.ISBN.ToLower().Contains(q))
                     || (b.Category != null && b.Category.ToLower().Contains(q))
                     || (b.Genre    != null && b.Genre.ToLower().Contains(q))
                     || b.BookId.ToString() == q)
            .ToListAsync();
    }

    public async Task AddAsync(Book book)
    {
        book.CreatedAt = DateTime.UtcNow;
        await _db.Books.AddAsync(book);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        var e = await _db.Books.FindAsync(book.BookId)
            ?? throw new InvalidOperationException($"Book {book.BookId} not found.");

        e.BookName    = book.BookName;
        e.Author      = book.Author;
        e.Category    = book.Category;
        e.Genre       = book.Genre;
        e.ISBN        = book.ISBN;

        int newIssued  = Math.Min(e.IssuedCopies, book.TotalCopies);
        e.TotalCopies  = book.TotalCopies;
        e.IssuedCopies = newIssued;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null) return;
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int bookId)
        => await _db.Books.AnyAsync(b => b.BookId == bookId);

    public async Task IssueBookAsync(int bookId, string memberName)
    {
        var book = await _db.Books.FindAsync(bookId)
            ?? throw new InvalidOperationException($"Book {bookId} not found.");
        if (book.RemainingCopies <= 0)
            throw new InvalidOperationException("No remaining copies available.");

        book.IssuedCopies++;
        book.LastIssuedTo = memberName;
        await _db.SaveChangesAsync();
    }

    public async Task ReturnBookAsync(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId)
            ?? throw new InvalidOperationException($"Book {bookId} not found.");
        if (book.IssuedCopies <= 0)
            throw new InvalidOperationException("Issued copies count is already zero.");

        book.IssuedCopies--;
        await _db.SaveChangesAsync();
    }
}
