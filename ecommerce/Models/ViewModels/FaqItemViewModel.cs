using System.ComponentModel.DataAnnotations;

namespace ecommerce.Models.ViewModels;

public class FaqItemViewModel
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Question is required.")]
    [MaxLength(500)]
    public string Question { get; set; } = string.Empty;

    [Required(ErrorMessage = "Answer is required.")]
    public string Answer { get; set; } = string.Empty;
}
