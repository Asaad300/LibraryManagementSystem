using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>Admin-only circulation (Issue / Return any member's books).</summary>
[AdminOnly]
public class CirculationController : Controller
{
    private readonly IBookRepository        _books;
    private readonly IMemberRepository      _members;
    private readonly ITransactionRepository _transactions;
    private readonly IReservationRepository _reservations;

    public CirculationController(
        IBookRepository books, IMemberRepository members,
        ITransactionRepository transactions, IReservationRepository reservations)
    {
        _books        = books;
        _members      = members;
        _transactions = transactions;
        _reservations = reservations;
    }

    // GET /Circulation
    public async Task<IActionResult> Index()
        => View(await BuildViewModelAsync());

    // POST /Circulation/Issue
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Issue(int bookId, int memberId)
    {
        try
        {
            var book   = await _books.GetByIdAsync(bookId);
            var member = await _members.GetByIdAsync(memberId);

            if (book   is null) { TempData["Error"] = "Book not found.";   return RedirectToAction(nameof(Index)); }
            if (member is null) { TempData["Error"] = "Member not found."; return RedirectToAction(nameof(Index)); }

            if (book.RemainingCopies <= 0)
            {
                TempData["Error"] = $"No remaining copies of \"{book.BookName}\" available.";
                return RedirectToAction(nameof(Index));
            }

            if (await _transactions.MemberHasActiveIssueAsync(memberId))
            {
                TempData["Error"] = $"{member.Name} already has an active issue. Return it first.";
                return RedirectToAction(nameof(Index));
            }

            await _books.IssueBookAsync(bookId, member.Name);
            await _transactions.AddAsync(new Transaction
                { BookId = bookId, MemberId = memberId, Action = "Issue", IsReturned = false });

            // Fulfil pending reservation if one exists
            var pending = (await _reservations.GetByMemberAsync(memberId))
                          .FirstOrDefault(r => r.BookId == bookId && r.Status == "Pending");
            if (pending != null)
                await _reservations.UpdateStatusAsync(pending.ReservationId, "Fulfilled");

            TempData["Success"] = $"\"{book.BookName}\" issued to {member.Name}.";
        }
        catch (Exception ex) { TempData["Error"] = $"Issue failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // POST /Circulation/Return
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int transactionId)
    {
        try
        {
            var tx = await _transactions.GetByIdAsync(transactionId);
            if (tx is null)        { TempData["Error"] = "Transaction not found.";       return RedirectToAction(nameof(Index)); }
            if (tx.IsReturned)     { TempData["Error"] = "Book already returned.";       return RedirectToAction(nameof(Index)); }

            await _transactions.MarkReturnedAsync(transactionId);
            await _transactions.AddAsync(new Transaction
                { BookId = tx.BookId, MemberId = tx.MemberId, Action = "Return", IsReturned = false });
            await _books.ReturnBookAsync(tx.BookId);

            TempData["Success"] = $"\"{tx.Book.BookName}\" returned by {tx.Member.Name}.";
        }
        catch (Exception ex) { TempData["Error"] = $"Return failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // ── Private helper ────────────────────────────────────────────────────
    private async Task<CirculationViewModel> BuildViewModelAsync()
    {
        var availableBooks = (await _books.GetAllAsync())
            .Where(b => b.RemainingCopies > 0)
            .Select(b => new BookSelectItem
                { BookId = b.BookId, BookName = b.BookName, RemainingCopies = b.RemainingCopies });

        var members = (await _members.GetAllAsync())
            .Select(m => new MemberSelectItem { MemberId = m.MemberId, Name = m.Name });

        var activeIssues = (await _transactions.GetActiveIssuesAsync())
            .Select(t => new ActiveIssueSelectItem
                { TransactionId = t.TransactionId, BookTitle = t.Book.BookName, MemberName = t.Member.Name });

        return new CirculationViewModel
        {
            AvailableBooks = availableBooks,
            Members        = members,
            ActiveIssues   = activeIssues
        };
    }
}
