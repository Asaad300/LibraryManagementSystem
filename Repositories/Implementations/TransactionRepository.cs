using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementations;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _db;
    public TransactionRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Transaction>> GetAllAsync()
        => await _db.Transactions.AsNoTracking()
               .Include(t => t.Book).Include(t => t.Member)
               .OrderByDescending(t => t.TransactionDate).ToListAsync();

    public async Task<IEnumerable<Transaction>> GetRecentAsync(int count = 10)
        => await _db.Transactions.AsNoTracking()
               .Include(t => t.Book).Include(t => t.Member)
               .OrderByDescending(t => t.TransactionDate).Take(count).ToListAsync();

    public async Task<IEnumerable<Transaction>> GetIssueTransactionsAsync(string search = "")
    {
        var q = _db.Transactions.AsNoTracking()
                   .Include(t => t.Book).Include(t => t.Member)
                   .Where(t => t.Action == "Issue");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(t => t.Book.BookName.ToLower().Contains(s)
                           || t.Member.Name.ToLower().Contains(s)
                           || t.Member.SeatNumber.ToLower().Contains(s));
        }
        return await q.OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetMemberIssuesAsync(int memberId, string search = "")
    {
        var q = _db.Transactions.AsNoTracking()
                   .Include(t => t.Book).Include(t => t.Member)
                   .Where(t => t.Action == "Issue" && t.MemberId == memberId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(t => t.Book.BookName.ToLower().Contains(s)
                           || (t.Book.Author.ToLower().Contains(s))
                           || (t.Book.Genre != null && t.Book.Genre.ToLower().Contains(s)));
        }
        return await q.OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetActiveIssuesAsync()
        => await _db.Transactions.AsNoTracking()
               .Include(t => t.Book).Include(t => t.Member)
               .Where(t => t.Action == "Issue" && !t.IsReturned)
               .OrderByDescending(t => t.TransactionDate).ToListAsync();

    public async Task<IEnumerable<Transaction>> GetActiveMemberIssuesAsync(int memberId)
        => await _db.Transactions.AsNoTracking()
               .Include(t => t.Book).Include(t => t.Member)
               .Where(t => t.Action == "Issue" && !t.IsReturned && t.MemberId == memberId)
               .OrderByDescending(t => t.TransactionDate).ToListAsync();

    public async Task<IEnumerable<Transaction>> GetOverdueAsync()
        => await _db.Transactions.AsNoTracking()
               .Include(t => t.Book).Include(t => t.Member)
               .Where(t => t.Action == "Issue" && !t.IsReturned
                         && t.DueDate != null && t.DueDate < DateTime.Now)
               .OrderBy(t => t.DueDate).ToListAsync();

    public async Task<int> GetOverdueCountAsync()
        => await _db.Transactions.CountAsync(t =>
               t.Action == "Issue" && !t.IsReturned
               && t.DueDate != null && t.DueDate < DateTime.Now);

    public async Task<bool> MemberHasActiveIssueAsync(int memberId)
        => await _db.Transactions.AnyAsync(
               t => t.MemberId == memberId && t.Action == "Issue" && !t.IsReturned);

    public async Task<Transaction?> GetByIdAsync(int transactionId)
        => await _db.Transactions
               .Include(t => t.Book).Include(t => t.Member)
               .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

    public async Task AddAsync(Transaction transaction)
    {
        transaction.TransactionDate = DateTime.Now;
        // Set 14-day due date for Issue transactions
        if (transaction.Action == "Issue")
            transaction.DueDate = DateTime.Now.AddDays(14);

        await _db.Transactions.AddAsync(transaction);
        await _db.SaveChangesAsync();
    }

    public async Task MarkReturnedAsync(int transactionId)
    {
        var tx = await _db.Transactions.FindAsync(transactionId)
            ?? throw new InvalidOperationException($"Transaction {transactionId} not found.");

        tx.IsReturned = true;

        // Calculate final fine at return time
        if (tx.DueDate.HasValue && DateTime.Now > tx.DueDate.Value)
            tx.LateFine = (decimal)(DateTime.Now - tx.DueDate.Value).TotalDays * 1m;

        await _db.SaveChangesAsync();
    }

    public async Task UpdateLateFineAsync(int transactionId)
    {
        var tx = await _db.Transactions.FindAsync(transactionId);
        if (tx is null || tx.IsReturned || !tx.DueDate.HasValue) return;

        if (DateTime.Now > tx.DueDate.Value)
            tx.LateFine = (decimal)(DateTime.Now - tx.DueDate.Value).TotalDays * 1m;
        else
            tx.LateFine = 0;

        await _db.SaveChangesAsync();
    }
}
