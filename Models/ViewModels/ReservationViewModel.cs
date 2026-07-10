namespace LibraryManagementSystem.Models.ViewModels;

public class ReservationViewModel
{
    public int      ReservationId { get; set; }
    public int      BookId        { get; set; }
    public string   BookTitle     { get; set; } = string.Empty;
    public string?  Genre         { get; set; }
    public string   MemberName    { get; set; } = string.Empty;
    public DateTime ReservedAt    { get; set; }
    public string   Status        { get; set; } = string.Empty;
    public int      RemainingCopies { get; set; }
}
