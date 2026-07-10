namespace LibraryManagementSystem.Models.ViewModels;

public class BooksListViewModel
{
    public IEnumerable<Book> Books  { get; set; } = Enumerable.Empty<Book>();
    public string            Search { get; set; } = string.Empty;
    public string            SortBy { get; set; } = "BookName";
    public string            Order  { get; set; } = "asc";
    /// <summary>True when viewed by a Student (read-only mode).</summary>
    public bool              IsStudentView { get; set; } = false;
}
