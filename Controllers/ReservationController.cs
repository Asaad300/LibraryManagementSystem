using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>
/// Reservation actions:
///  - Students POST to /Reservation/Reserve to reserve a book.
///  - Admin GET /Reservation/Pending to see all pending reservations.
/// </summary>
public class ReservationController : Controller
{
    private readonly IReservationRepository _reservations;
    private readonly IBookRepository        _books;

    public ReservationController(IReservationRepository reservations, IBookRepository books)
    {
        _reservations = reservations;
        _books        = books;
    }

    // ── POST /Reservation/Reserve  (Students only) ────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    [StudentOnly]
    public async Task<IActionResult> Reserve(int bookId)
    {
        int mid = HttpContext.Session.GetInt32("MemberId") ?? 0;

        var book = await _books.GetByIdAsync(bookId);
        if (book is null) { TempData["Error"] = "Book not found."; return RedirectToAction("Books", "Student"); }

        if (book.RemainingCopies > 0)
        {
            TempData["Error"] = "This book is currently available — borrow it instead of reserving.";
            return RedirectToAction("BookDetail", "Student", new { id = bookId });
        }

        if (await _reservations.ExistsAsync(mid, bookId))
        {
            TempData["Error"] = "You already have a pending reservation for this book.";
            return RedirectToAction("BookDetail", "Student", new { id = bookId });
        }

        await _reservations.AddAsync(new Reservation
            { BookId = bookId, MemberId = mid, Status = "Pending" });

        TempData["Success"] = $"Reservation for \"{book.BookName}\" placed successfully.";
        return RedirectToAction("Reservations", "Student");
    }

    // ── GET /Reservation/Pending  (Admin only) ────────────────────────────
    [AdminOnly]
    public async Task<IActionResult> Pending()
    {
        var list = (await _reservations.GetPendingAsync())
                   .Select(r => new ReservationViewModel
                   {
                       ReservationId = r.ReservationId,
                       BookId        = r.BookId,
                       BookTitle     = r.Book?.BookName  ?? "",
                       Genre         = r.Book?.Genre,
                       MemberName    = r.Member?.Name    ?? "",
                       ReservedAt    = r.ReservedAt,
                       Status        = r.Status,
                       RemainingCopies = r.Book?.RemainingCopies ?? 0
                   });
        return View(list);
    }

    // ── POST /Reservation/Fulfil  (Admin only) ────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    [AdminOnly]
    public async Task<IActionResult> Fulfil(int reservationId)
    {
        await _reservations.UpdateStatusAsync(reservationId, "Fulfilled");
        TempData["Success"] = "Reservation marked as fulfilled.";
        return RedirectToAction(nameof(Pending));
    }

    // ── POST /Reservation/Cancel  (Admin only) ────────────────────────────
    [HttpPost, ValidateAntiForgeryToken]
    [AdminOnly]
    public async Task<IActionResult> Cancel(int reservationId)
    {
        await _reservations.UpdateStatusAsync(reservationId, "Cancelled");
        TempData["Success"] = "Reservation cancelled.";
        return RedirectToAction(nameof(Pending));
    }
}
