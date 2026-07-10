namespace LibraryManagementSystem.Models.ViewModels;

public class MembersListViewModel
{
    public IEnumerable<Member> Members { get; set; } = Enumerable.Empty<Member>();
    public string              Search  { get; set; } = string.Empty;
    public string              SortBy  { get; set; } = "Name";
    public string              Order   { get; set; } = "asc";
}
