namespace LibraryManagementSystem.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalBooks        { get; set; }
    public int TotalMembers      { get; set; }
    public int BooksIssued       { get; set; }
    public int AvailableBooks    { get; set; }
    public int OverdueBooks      { get; set; }

    public IEnumerable<RecentTransactionRow> RecentTransactions { get; set; }
        = Enumerable.Empty<RecentTransactionRow>();
}

public class RecentTransactionRow
{
    public string   BookTitle  { get; set; } = string.Empty;
    public string   MemberName { get; set; } = string.Empty;
    public string   Action     { get; set; } = string.Empty;
    public DateTime Date       { get; set; }
}
