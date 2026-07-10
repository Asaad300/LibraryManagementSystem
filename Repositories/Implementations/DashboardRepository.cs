using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementations;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _db;
    public DashboardRepository(AppDbContext db) => _db = db;

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var now = DateTime.Now;

        var totalBooks   = await _db.Books.CountAsync();
        var totalMembers = await _db.Members.CountAsync();
        var booksIssued  = await _db.Books.SumAsync(b => (int?)b.IssuedCopies) ?? 0;
        var available    = await _db.Books.SumAsync(b => (int?)b.RemainingCopies) ?? 0;
        var overdue      = await _db.Transactions.CountAsync(t =>
                                   t.Action == "Issue" && !t.IsReturned
                                   && t.DueDate != null && t.DueDate < now);
        var recent       = await _db.Transactions.AsNoTracking()
                                   .Include(t => t.Book).Include(t => t.Member)
                                   .OrderByDescending(t => t.TransactionDate)
                                   .Take(10)
                                   .Select(t => new RecentTransactionRow
                                   {
                                       BookTitle  = t.Book.BookName,
                                       MemberName = t.Member.Name,
                                       Action     = t.Action,
                                       Date       = t.TransactionDate
                                   })
                                   .ToListAsync();

        return new DashboardViewModel
        {
            TotalBooks         = totalBooks,
            TotalMembers       = totalMembers,
            BooksIssued        = booksIssued,
            AvailableBooks     = available,
            OverdueBooks       = overdue,
            RecentTransactions = recent
        };
    }
}
