using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface IReservationRepository
{
    /// <summary>All reservations for a specific book (pending first).</summary>
    Task<IEnumerable<Reservation>> GetByBookAsync(int bookId);

    /// <summary>All reservations made by a specific member.</summary>
    Task<IEnumerable<Reservation>> GetByMemberAsync(int memberId);

    /// <summary>All pending reservations — shown in the Admin panel.</summary>
    Task<IEnumerable<Reservation>> GetPendingAsync();

    Task<Reservation?> GetByIdAsync(int reservationId);

    /// <summary>Returns true if the member already has a pending reservation for this book.</summary>
    Task<bool> ExistsAsync(int memberId, int bookId);

    Task AddAsync(Reservation reservation);
    Task UpdateStatusAsync(int reservationId, string status);
    Task DeleteAsync(int reservationId);
}
