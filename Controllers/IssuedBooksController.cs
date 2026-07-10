using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>Admin-only log of all issue transactions.</summary>
[AdminOnly]
public class IssuedBooksController : Controller
{
    private readonly ITransactionRepository _transactions;
    private readonly ISortService           _sorter;

    public IssuedBooksController(ITransactionRepository transactions, ISortService sorter)
    {
        _transactions = transactions;
        _sorter       = sorter;
    }

    // GET /IssuedBooks
    public async Task<IActionResult> Index(string search = "", string sortBy = "IssueDate", string order = "desc")
    {
        var txList = (await _transactions.GetIssueTransactionsAsync(search)).ToList();

        var rows = txList.Select(t => new IssuedBookRow
        {
            TransactionId = t.TransactionId,
            BookId        = t.BookId,
            BookTitle     = t.Book?.BookName   ?? "Unknown",
            MemberId      = t.MemberId,
            MemberName    = t.Member?.Name     ?? "Unknown",
            SeatNumber    = t.Member?.SeatNumber ?? "",
            IssueDate     = t.TransactionDate,
            DueDate       = t.DueDate,
            IsReturned    = t.IsReturned,
            LateFine      = t.LateFine
        }).ToList();

        bool asc = order != "desc";
        switch (sortBy.ToLower())
        {
            case "booktitle":  _sorter.QuickSort(rows, r => r.BookTitle,               asc); break;
            case "membername": _sorter.QuickSort(rows, r => r.MemberName,              asc); break;
            case "duedate":    _sorter.QuickSort(rows, r => r.DueDate ?? DateTime.MaxValue, asc); break;
            case "status":     _sorter.QuickSort(rows, r => r.IsReturned ? 1 : 0,      asc); break;
            default:           _sorter.QuickSort(rows, r => r.IssueDate,               asc); break;
        }

        return View(new IssuedBooksViewModel { Rows = rows, Search = search });
    }
}
