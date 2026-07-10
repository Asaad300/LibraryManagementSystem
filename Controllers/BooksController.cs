using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>
/// Admin-only Books CRUD with Genre, search and manual QuickSort.
/// Students use Student/Books instead.
/// </summary>
[AdminOnly]
public class BooksController : Controller
{
    private readonly IBookRepository _books;
    private readonly ISortService    _sorter;

    public BooksController(IBookRepository books, ISortService sorter)
    {
        _books  = books;
        _sorter = sorter;
    }

    // GET /Books
    public async Task<IActionResult> Index(string search = "", string sortBy = "BookName", string order = "asc")
    {
        var list = (await _books.SearchAsync(search)).ToList();

        bool asc = order != "desc";
        switch (sortBy.ToLower())
        {
            case "author":          _sorter.QuickSort(list, b => b.Author,                asc); break;
            case "category":        _sorter.QuickSort(list, b => b.Category     ?? "",    asc); break;
            case "genre":           _sorter.QuickSort(list, b => b.Genre        ?? "",    asc); break;
            case "totalcopies":     _sorter.QuickSort(list, b => b.TotalCopies,           asc); break;
            case "remainingcopies": _sorter.QuickSort(list, b => b.RemainingCopies,       asc); break;
            default:                _sorter.QuickSort(list, b => b.BookName,              asc); break;
        }

        return View(new BooksListViewModel
        {
            Books  = list,
            Search = search,
            SortBy = sortBy,
            Order  = order,
            IsStudentView = false
        });
    }

    // GET /Books/GetBook/5  (AJAX for edit modal)
    [HttpGet]
    public async Task<IActionResult> GetBook(int id)
    {
        var b = await _books.GetByIdAsync(id);
        if (b is null) return NotFound();
        return Json(new
        {
            b.BookId, b.BookName, b.Author,
            b.Category, b.Genre, b.ISBN, b.TotalCopies
        });
    }

    // POST /Books/Save
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(BookViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" | ",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        try
        {
            if (vm.BookId == 0)
            {
                await _books.AddAsync(new Book
                {
                    BookName    = vm.BookName.Trim(),
                    Author      = vm.Author.Trim(),
                    Category    = vm.Category?.Trim(),
                    Genre       = vm.Genre?.Trim(),
                    ISBN        = vm.ISBN?.Trim(),
                    TotalCopies = vm.TotalCopies,
                    IssuedCopies = 0
                });
                TempData["Success"] = "Book added successfully.";
            }
            else
            {
                var existing = await _books.GetByIdAsync(vm.BookId);
                if (existing is null) { TempData["Error"] = "Book not found."; return RedirectToAction(nameof(Index)); }

                existing.BookName    = vm.BookName.Trim();
                existing.Author      = vm.Author.Trim();
                existing.Category    = vm.Category?.Trim();
                existing.Genre       = vm.Genre?.Trim();
                existing.ISBN        = vm.ISBN?.Trim();
                existing.TotalCopies = vm.TotalCopies;

                await _books.UpdateAsync(existing);
                TempData["Success"] = "Book updated successfully.";
            }
        }
        catch (Exception ex) { TempData["Error"] = $"Operation failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // POST /Books/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (!await _books.ExistsAsync(id)) { TempData["Error"] = "Book not found."; return RedirectToAction(nameof(Index)); }
            await _books.DeleteAsync(id);
            TempData["Success"] = "Book deleted successfully.";
        }
        catch (Exception ex) { TempData["Error"] = $"Could not delete book: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Books/Create")]
    public IActionResult Create() => RedirectToAction(nameof(Index));

    [HttpGet("Books/Edit")]
    public IActionResult Edit() => RedirectToAction(nameof(Index));

    [HttpGet("Books/Delete")]
    public IActionResult DeleteGet() => RedirectToAction(nameof(Index));
}
