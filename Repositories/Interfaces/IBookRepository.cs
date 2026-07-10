using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int bookId);
    Task<IEnumerable<Book>> SearchAsync(string query);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int bookId);
    Task<bool> ExistsAsync(int bookId);

    /// <summary>Atomically increments IssuedCopies and updates LastIssuedTo.</summary>
    Task IssueBookAsync(int bookId, string memberName);

    /// <summary>Atomically decrements IssuedCopies.</summary>
    Task ReturnBookAsync(int bookId);
}
