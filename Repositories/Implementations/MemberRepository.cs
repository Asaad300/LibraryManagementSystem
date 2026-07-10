using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementations;

public class MemberRepository : IMemberRepository
{
    private readonly AppDbContext _db;

    public MemberRepository(AppDbContext db) => _db = db;

    // ── Read ─────────────────────────────────────────────────────────────────

    public async Task<IEnumerable<Member>> GetAllAsync()
        => await _db.Members.AsNoTracking().ToListAsync();

    public async Task<Member?> GetByIdAsync(int memberId)
        => await _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.MemberId == memberId);

    public async Task<Member?> GetByNameAsync(string name)
        => await _db.Members.AsNoTracking()
               .FirstOrDefaultAsync(m => m.Name.ToLower() == name.ToLower());

    public async Task<IEnumerable<Member>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetAllAsync();

        var q = query.Trim().ToLower();

        return await _db.Members
            .AsNoTracking()
            .Where(m =>
                m.Name.ToLower().Contains(q)       ||
                m.SeatNumber.ToLower().Contains(q) ||
                (m.Email != null && m.Email.ToLower().Contains(q)) ||
                (m.Phone != null && m.Phone.ToLower().Contains(q)))
            .ToListAsync();
    }

    public async Task<bool> SeatNumberExistsAsync(string seatNumber, int excludeMemberId = 0)
        => await _db.Members.AnyAsync(m =>
               m.SeatNumber == seatNumber && m.MemberId != excludeMemberId);

    // ── Auth ─────────────────────────────────────────────────────────────────

    public async Task<Member?> AuthenticateAsync(string name, string plainPassword)
    {
        // Case-insensitive name lookup
        var member = await _db.Members
            .FirstOrDefaultAsync(m => m.Name.ToLower() == name.Trim().ToLower());

        if (member is null) return null;

        // Verify BCrypt hash
        bool valid = BCrypt.Net.BCrypt.Verify(plainPassword, member.Password);
        return valid ? member : null;
    }

    // ── Write ────────────────────────────────────────────────────────────────

    public async Task AddAsync(Member member)
    {
        member.CreatedAt = DateTime.UtcNow;
        // Hash the plain-text password before persisting
        member.Password  = BCrypt.Net.BCrypt.HashPassword(member.Password);
        await _db.Members.AddAsync(member);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Member member)
    {
        var existing = await _db.Members.FindAsync(member.MemberId)
            ?? throw new InvalidOperationException($"Member {member.MemberId} not found.");

        existing.SeatNumber = member.SeatNumber;
        existing.Name       = member.Name;
        existing.Email      = member.Email;
        existing.Phone      = member.Phone;

        // Preserve role if not explicitly changed
        if (!string.IsNullOrWhiteSpace(member.Role))
            existing.Role = member.Role;

        // Only re-hash password if a new one was supplied
        if (!string.IsNullOrWhiteSpace(member.Password))
            existing.Password = BCrypt.Net.BCrypt.HashPassword(member.Password);

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int memberId)
    {
        var member = await _db.Members.FindAsync(memberId);
        if (member is null) return;

        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
    }
}
