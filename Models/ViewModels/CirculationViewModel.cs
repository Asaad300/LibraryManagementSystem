namespace LibraryManagementSystem.Models.ViewModels;

/// <summary>Populates the Circulation page dropdowns.</summary>
public class CirculationViewModel
{
    public IEnumerable<BookSelectItem>        AvailableBooks       { get; set; }
        = Enumerable.Empty<BookSelectItem>();

    public IEnumerable<MemberSelectItem>      Members              { get; set; }
        = Enumerable.Empty<MemberSelectItem>();

    public IEnumerable<ActiveIssueSelectItem> ActiveIssues         { get; set; }
        = Enumerable.Empty<ActiveIssueSelectItem>();
}

public class BookSelectItem
{
    public int    BookId         { get; set; }
    public string BookName       { get; set; } = string.Empty;
    public int    RemainingCopies { get; set; }
}

public class MemberSelectItem
{
    public int    MemberId { get; set; }
    public string Name     { get; set; } = string.Empty;
}

public class ActiveIssueSelectItem
{
    public int    TransactionId { get; set; }
    public string BookTitle     { get; set; } = string.Empty;
    public string MemberName    { get; set; } = string.Empty;
}
