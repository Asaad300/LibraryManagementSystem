namespace LibraryManagementSystem.Models.ViewModels;

public class IssuedBooksViewModel
{
    public IEnumerable<IssuedBookRow> Rows   { get; set; } = Enumerable.Empty<IssuedBookRow>();
    public string                     Search { get; set; } = string.Empty;
}

public class IssuedBookRow
{
    public int       TransactionId { get; set; }
    public int       BookId        { get; set; }
    public string    BookTitle     { get; set; } = string.Empty;
    public int       MemberId      { get; set; }
    public string    MemberName    { get; set; } = string.Empty;
    public string    SeatNumber    { get; set; } = string.Empty;
    public DateTime  IssueDate     { get; set; }
    public DateTime? DueDate       { get; set; }
    public bool      IsReturned    { get; set; }
    public DateTime? ReturnDate    { get; set; }
    public decimal   LateFine      { get; set; }
    public bool      IsOverdue     => !IsReturned && DueDate.HasValue && DueDate.Value < DateTime.Now;
}
