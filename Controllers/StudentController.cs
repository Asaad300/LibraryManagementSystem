using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>
/// Student panel — all actions restricted to Student role.
/// Students can browse books, borrow/return their own books, view history, and edit their profile.
/// </summary>
[StudentOnly]
public class StudentController : Controller
{
    private readonly IBookRepository        _books;
    private readonly IMemberRepository      _members;
    private readonly ITransactionRepository _transactions;
    private readonly IReservationRepository _reservations;
    private readonly ISortService           _sorter;

    public StudentController(
        IBookRepository books, IMemberRepository members,
        ITransactionRepository transactions, IReservationRepository reservations,
        ISortService sorter)
    {
        _books        = books;
        _members      = members;
        _transactions = transactions;
        _reservations = reservations;
        _sorter       = sorter;
    }

    // ── Helper: get the logged-in student's MemberId ──────────────────────
    private int CurrentMemberId => HttpContext.Session.GetInt32("MemberId") ?? 0;

    // ── GET /Student  (Dashboard) ─────────────────────────────────────────
    public async Task<IActionResult> Index()
    {
        int mid = CurrentMemberId;

        var activeIssues    = (await _transactions.GetActiveMemberIssuesAsync(mid)).ToList();
        var allIssues       = (await _transactions.GetMemberIssuesAsync(mid)).ToList();
        var recentActivity  = (await _transactions.GetRecentAsync(5))
                              .Where(t => t.MemberId == mid)
                              .Select(t => new RecentTransactionRow
                              {
                                  BookTitle  = t.Book?.BookName  ?? "",
                                  MemberName = t.Member?.Name   ?? "",
                                  Action     = t.Action,
                                  Date       = t.TransactionDate
                              }).ToList();

        decimal totalFines  = allIssues.Sum(t => t.LateFine);

        var activeRows = activeIssues.Select(t => new IssuedBookRow
        {
            TransactionId = t.TransactionId,
            BookId        = t.BookId,
            BookTitle     = t.Book?.BookName ?? "",
            MemberId      = t.MemberId,
            MemberName    = t.Member?.Name  ?? "",
            SeatNumber    = t.Member?.SeatNumber ?? "",
            IssueDate     = t.TransactionDate,
            DueDate       = t.DueDate,
            IsReturned    = false,
            LateFine      = t.LateFine
        }).ToList();

        var vm = new StudentDashboardViewModel
        {
            MemberName        = HttpContext.Session.GetString("MemberName") ?? "",
            TotalBooks        = await _books.GetAllAsync().ContinueWith(t => t.Result.Count()),
            CurrentlyBorrowed = activeIssues.Count,
            TotalBorrowed     = allIssues.Count,
            TotalReturned     = allIssues.Count(t => t.IsReturned),
            TotalFines        = totalFines,
            ActiveIssues      = activeRows,
            RecentActivity    = recentActivity
        };
        return View(vm);
    }

    // ── GET /Student/Books  (Browse catalogue — read-only) ────────────────
    public async Task<IActionResult> Books(string search = "", string sortBy = "BookName", string order = "asc")
    {
        var list = (await _books.SearchAsync(search)).ToList();

        bool asc = order != "desc";
        switch (sortBy.ToLower())
        {
            case "author":          _sorter.QuickSort(list, b => b.Author,           asc); break;
            case "category":        _sorter.QuickSort(list, b => b.Category ?? "",   asc); break;
            case "genre":           _sorter.QuickSort(list, b => b.Genre    ?? "",   asc); break;
            case "remainingcopies": _sorter.QuickSort(list, b => b.RemainingCopies,  asc); break;
            default:                _sorter.QuickSort(list, b => b.BookName,         asc); break;
        }

        return View(new BooksListViewModel
        {
            Books         = list,
            Search        = search,
            SortBy        = sortBy,
            Order         = order,
            IsStudentView = true
        });
    }

    // ── GET /Student/BookDetail/5 ─────────────────────────────────────────
    public async Task<IActionResult> BookDetail(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book is null) return NotFound();

        int mid = CurrentMemberId;
        bool hasActiveIssue   = await _transactions.MemberHasActiveIssueAsync(mid);
        bool alreadyReserved  = await _reservations.ExistsAsync(mid, id);

        ViewBag.HasActiveIssue  = hasActiveIssue;
        ViewBag.AlreadyReserved = alreadyReserved;
        return View(book);
    }

    // ── POST /Student/Borrow  (Student borrows for themselves only) ───────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(int bookId)
    {
        int mid = CurrentMemberId;
        try
        {
            var book   = await _books.GetByIdAsync(bookId);
            var member = await _members.GetByIdAsync(mid);

            if (book is null)   { TempData["Error"] = "Book not found.";   return RedirectToAction(nameof(Books)); }
            if (member is null) { TempData["Error"] = "Member not found."; return RedirectToAction(nameof(Books)); }

            if (book.RemainingCopies <= 0)
            {
                TempData["Error"] = $"No remaining copies of \"{book.BookName}\". You may reserve it below.";
                return RedirectToAction(nameof(BookDetail), new { id = bookId });
            }

            if (await _transactions.MemberHasActiveIssueAsync(mid))
            {
                TempData["Error"] = "You already have a borrowed book. Return it before borrowing another.";
                return RedirectToAction(nameof(Index));
            }

            await _books.IssueBookAsync(bookId, member.Name);
            await _transactions.AddAsync(new Transaction
                { BookId = bookId, MemberId = mid, Action = "Issue", IsReturned = false });

            TempData["Success"] = $"\"{book.BookName}\" borrowed successfully. Due in 14 days.";
        }
        catch (Exception ex) { TempData["Error"] = $"Borrow failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // ── POST /Student/Return  (Student returns only their own book) ───────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int transactionId)
    {
        int mid = CurrentMemberId;
        try
        {
            var tx = await _transactions.GetByIdAsync(transactionId);

            if (tx is null)            { TempData["Error"] = "Transaction not found.";        return RedirectToAction(nameof(Index)); }
            if (tx.MemberId != mid)    { TempData["Error"] = "You can only return your own books."; return RedirectToAction(nameof(Index)); }
            if (tx.IsReturned)         { TempData["Error"] = "This book is already returned."; return RedirectToAction(nameof(Index)); }

            await _transactions.MarkReturnedAsync(transactionId);
            await _transactions.AddAsync(new Transaction
                { BookId = tx.BookId, MemberId = mid, Action = "Return", IsReturned = false });
            await _books.ReturnBookAsync(tx.BookId);

            decimal fine = (await _transactions.GetByIdAsync(transactionId))?.LateFine ?? 0;
            TempData["Success"] = fine > 0
                ? $"\"{tx.Book.BookName}\" returned. Late fine: PKR {fine:0.00}."
                : $"\"{tx.Book.BookName}\" returned successfully.";
        }
        catch (Exception ex) { TempData["Error"] = $"Return failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // ── GET /Student/History  (Full borrowing history) ────────────────────
    public async Task<IActionResult> History(string search = "", string sortBy = "IssueDate", string order = "desc")
    {
        int mid  = CurrentMemberId;
        var txList = (await _transactions.GetMemberIssuesAsync(mid, search)).ToList();

        var rows = txList.Select(t => new IssuedBookRow
        {
            TransactionId = t.TransactionId,
            BookId        = t.BookId,
            BookTitle     = t.Book?.BookName  ?? "Unknown",
            MemberId      = t.MemberId,
            MemberName    = t.Member?.Name    ?? "Unknown",
            SeatNumber    = t.Member?.SeatNumber ?? "",
            IssueDate     = t.TransactionDate,
            DueDate       = t.DueDate,
            IsReturned    = t.IsReturned,
            LateFine      = t.LateFine
        }).ToList();

        bool asc = order != "desc";
        switch (sortBy.ToLower())
        {
            case "booktitle": _sorter.QuickSort(rows, r => r.BookTitle,                    asc); break;
            case "duedate":   _sorter.QuickSort(rows, r => r.DueDate ?? DateTime.MaxValue, asc); break;
            case "status":    _sorter.QuickSort(rows, r => r.IsReturned ? 1 : 0,           asc); break;
            default:          _sorter.QuickSort(rows, r => r.IssueDate,                    asc); break;
        }

        return View(new IssuedBooksViewModel { Rows = rows, Search = search });
    }

    // ── GET /Student/Profile ──────────────────────────────────────────────
    public async Task<IActionResult> Profile()
    {
        int mid    = CurrentMemberId;
        var member = await _members.GetByIdAsync(mid);
        if (member is null) return RedirectToAction("Login", "Account");

        return View(new StudentProfileViewModel
        {
            MemberId = member.MemberId,
            Name     = member.Name,
            Email    = member.Email,
            Phone    = member.Phone
        });
    }

    // ── POST /Student/Profile ─────────────────────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(StudentProfileViewModel vm)
    {
        // ConfirmPassword validation only needed if NewPassword supplied
        if (string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            ModelState.Remove(nameof(vm.NewPassword));
            ModelState.Remove(nameof(vm.ConfirmPassword));
        }

        if (vm.Name.Trim().Equals("Kazim Hussain", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(vm.Name), "The name 'Kazim Hussain' is reserved for the Administrator.");
        }

        if (!ModelState.IsValid)
            return View(vm);

        int mid    = CurrentMemberId;
        var member = await _members.GetByIdAsync(mid);
        if (member is null) return RedirectToAction("Login", "Account");

        // Students cannot change their own seat number or role
        member.Name  = vm.Name.Trim();
        member.Email = vm.Email?.Trim();
        member.Phone = vm.Phone?.Trim();

        if (!string.IsNullOrWhiteSpace(vm.NewPassword))
            member.Password = vm.NewPassword;   // repo will hash it

        await _members.UpdateAsync(member);

        // Update session name if changed
        HttpContext.Session.SetString("MemberName", member.Name);
        TempData["Success"] = "Profile updated successfully.";

        return RedirectToAction(nameof(Profile));
    }

    // ── GET /Student/Reservations ─────────────────────────────────────────
    public async Task<IActionResult> Reservations()
    {
        int mid  = CurrentMemberId;
        var list = (await _reservations.GetByMemberAsync(mid))
                    .Select(r => new ReservationViewModel
                    {
                        ReservationId = r.ReservationId,
                        BookId        = r.BookId,
                        BookTitle     = r.Book?.BookName ?? "",
                        Genre         = r.Book?.Genre,
                        MemberName    = r.Member?.Name  ?? "",
                        ReservedAt    = r.ReservedAt,
                        Status        = r.Status,
                        RemainingCopies = r.Book?.RemainingCopies ?? 0
                    });
        return View(list);
    }

    // ── POST /Student/CancelReservation ───────────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReservation(int reservationId)
    {
        int mid = CurrentMemberId;
        var r   = await _reservations.GetByIdAsync(reservationId);

        if (r is null || r.MemberId != mid)
        {
            TempData["Error"] = "Reservation not found.";
            return RedirectToAction(nameof(Reservations));
        }

        await _reservations.UpdateStatusAsync(reservationId, "Cancelled");
        TempData["Success"] = "Reservation cancelled.";
        return RedirectToAction(nameof(Reservations));
    }
}
