using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories.Interfaces;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int memberId);
    Task<Member?> GetByNameAsync(string name);
    Task<IEnumerable<Member>> SearchAsync(string query);
    Task AddAsync(Member member);
    Task UpdateAsync(Member member);
    Task DeleteAsync(int memberId);
    Task<bool> SeatNumberExistsAsync(string seatNumber, int excludeMemberId = 0);

    /// <summary>Validates login credentials; returns the matching member or null.</summary>
    Task<Member?> AuthenticateAsync(string name, string plainPassword);
}
