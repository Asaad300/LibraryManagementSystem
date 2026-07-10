namespace LibraryManagementSystem.Models.ViewModels;

public class StudentDashboardViewModel
{
    public string MemberName        { get; set; } = string.Empty;
    public int    TotalBooks        { get; set; }
    public int    CurrentlyBorrowed { get; set; }
    public int    TotalBorrowed     { get; set; }
    public int    TotalReturned     { get; set; }
    public decimal TotalFines       { get; set; }

    public IEnumerable<IssuedBookRow>     ActiveIssues        { get; set; } = Enumerable.Empty<IssuedBookRow>();
    public IEnumerable<RecentTransactionRow> RecentActivity   { get; set; } = Enumerable.Empty<RecentTransactionRow>();
}
