namespace ecommerce.Models.ViewModels;

public class BulkEditViewModel
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<int> SelectedSlotIds { get; set; } = new();
    public bool Block { get; set; }
}
