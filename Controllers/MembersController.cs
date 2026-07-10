using LibraryManagementSystem.Filters;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>Admin-only Member CRUD with search and manual QuickSort.</summary>
[AdminOnly]
public class MembersController : Controller
{
    private readonly IMemberRepository _members;
    private readonly ISortService      _sorter;

    public MembersController(IMemberRepository members, ISortService sorter)
    {
        _members = members;
        _sorter  = sorter;
    }

    // GET /Members
    public async Task<IActionResult> Index(string search = "", string sortBy = "Name", string order = "asc")
    {
        var list = (await _members.SearchAsync(search)).ToList();

        bool asc = order != "desc";
        switch (sortBy.ToLower())
        {
            case "seatnumber": _sorter.QuickSort(list, m => m.SeatNumber,        asc); break;
            case "role":       _sorter.QuickSort(list, m => m.Role,              asc); break;
            case "email":      _sorter.QuickSort(list, m => m.Email ?? "",       asc); break;
            case "createdat":  _sorter.QuickSort(list, m => m.CreatedAt,         asc); break;
            default:           _sorter.QuickSort(list, m => m.Name,              asc); break;
        }

        return View(new MembersListViewModel { Members = list, Search = search, SortBy = sortBy, Order = order });
    }

    // GET /Members/GetMember/5  (AJAX)
    [HttpGet]
    public async Task<IActionResult> GetMember(int id)
    {
        var m = await _members.GetByIdAsync(id);
        if (m is null) return NotFound();
        return Json(new { m.MemberId, m.SeatNumber, m.Name, m.Email, m.Phone, m.Role });
    }

    // POST /Members/Save
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(MemberViewModel vm)
    {
        if (vm.MemberId != 0) ModelState.Remove(nameof(vm.Password));

        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        try
        {
            if (await _members.SeatNumberExistsAsync(vm.SeatNumber.Trim(), vm.MemberId))
            {
                TempData["Error"] = $"Seat number '{vm.SeatNumber}' is already registered.";
                return RedirectToAction(nameof(Index));
            }

            var determinedRole = vm.Name.Trim().Equals("Kazim Hussain", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Student";

            if (vm.MemberId == 0)
            {
                if (string.IsNullOrWhiteSpace(vm.Password))
                {
                    TempData["Error"] = "Password is required for new members.";
                    return RedirectToAction(nameof(Index));
                }
                await _members.AddAsync(new Member
                {
                    SeatNumber = vm.SeatNumber.Trim(),
                    Name       = vm.Name.Trim(),
                    Password   = vm.Password,
                    Role       = determinedRole,
                    Email      = vm.Email?.Trim(),
                    Phone      = vm.Phone?.Trim()
                });
                TempData["Success"] = "Member added successfully.";
            }
            else
            {
                await _members.UpdateAsync(new Member
                {
                    MemberId   = vm.MemberId,
                    SeatNumber = vm.SeatNumber.Trim(),
                    Name       = vm.Name.Trim(),
                    Password   = vm.Password ?? string.Empty,
                    Role       = determinedRole,
                    Email      = vm.Email?.Trim(),
                    Phone      = vm.Phone?.Trim()
                });
                TempData["Success"] = "Member updated successfully.";
            }
        }
        catch (Exception ex) { TempData["Error"] = $"Operation failed: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    // POST /Members/Delete/5
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _members.DeleteAsync(id);
            TempData["Success"] = "Member deleted successfully.";
        }
        catch (Exception ex) { TempData["Error"] = $"Could not delete member: {ex.Message}"; }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Members/Delete")]
    public IActionResult DeleteGet() => RedirectToAction(nameof(Index));
}
