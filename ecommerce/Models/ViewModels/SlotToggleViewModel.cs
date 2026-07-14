namespace ecommerce.Models.ViewModels;

public class SlotToggleViewModel
{
    public int SlotId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayTime { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}
