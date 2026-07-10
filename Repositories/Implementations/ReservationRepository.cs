using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementations;

public class ReservationRepository : IReservationRepository
{
    private readonly AppDbContext _db;
    public ReservationRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Reservation>> GetByBookAsync(int bookId)
        => await _db.Reservations
               .AsNoTracking()
               .Include(r => r.Member)
               .Include(r => r.Book)
               .Where(r => r.BookId == bookId)
               .OrderBy(r => r.Status == "Pending" ? 0 : 1)
               .ThenBy(r => r.ReservedAt)
               .ToListAsync();

    public async Task<IEnumerable<Reservation>> GetByMemberAsync(int memberId)
        => await _db.Reservations
               .AsNoTracking()
               .Include(r => r.Book)
               .Where(r => r.MemberId == memberId)
               .OrderByDescending(r => r.ReservedAt)
               .ToListAsync();

    public async Task<IEnumerable<Reservation>> GetPendingAsync()
        => await _db.Reservations
               .AsNoTracking()
               .Include(r => r.Book)
               .Include(r => r.Member)
               .Where(r => r.Status == "Pending")
               .OrderBy(r => r.ReservedAt)
               .ToListAsync();

    public async Task<Reservation?> GetByIdAsync(int reservationId)
        => await _db.Reservations
               .Include(r => r.Book)
               .Include(r => r.Member)
               .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

    public async Task<bool> ExistsAsync(int memberId, int bookId)
        => await _db.Reservations.AnyAsync(r =>
               r.MemberId == memberId && r.BookId == bookId && r.Status == "Pending");

    public async Task AddAsync(Reservation reservation)
    {
        reservation.ReservedAt = DateTime.Now;
        await _db.Reservations.AddAsync(reservation);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int reservationId, string status)
    {
        var r = await _db.Reservations.FindAsync(reservationId);
        if (r is null) return;
        r.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int reservationId)
    {
        var r = await _db.Reservations.FindAsync(reservationId);
        if (r is null) return;
        _db.Reservations.Remove(r);
        await _db.SaveChangesAsync();
    }
}
