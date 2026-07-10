using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface ITransactionRepository
{
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<IEnumerable<Transaction>> GetRecentAsync(int count = 10);

    /// <summary>All Issue transactions, with optional search.</summary>
    Task<IEnumerable<Transaction>> GetIssueTransactionsAsync(string search = "");

    /// <summary>Issue transactions for a specific member (student history).</summary>
    Task<IEnumerable<Transaction>> GetMemberIssuesAsync(int memberId, string search = "");

    /// <summary>Active (unreturned) issues.</summary>
    Task<IEnumerable<Transaction>> GetActiveIssuesAsync();

    /// <summary>Active issues for a specific member.</summary>
    Task<IEnumerable<Transaction>> GetActiveMemberIssuesAsync(int memberId);

    /// <summary>All overdue (unreturned and past due-date) issues.</summary>
    Task<IEnumerable<Transaction>> GetOverdueAsync();

    /// <summary>Count of overdue issues.</summary>
    Task<int> GetOverdueCountAsync();

    Task<bool> MemberHasActiveIssueAsync(int memberId);

    Task AddAsync(Transaction transaction);
    Task MarkReturnedAsync(int transactionId);
    Task<Transaction?> GetByIdAsync(int transactionId);

    /// <summary>Recalculates and persists the late fine for an issue transaction.</summary>
    Task UpdateLateFineAsync(int transactionId);
}
