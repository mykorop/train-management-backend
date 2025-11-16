using System.ComponentModel.DataAnnotations;

namespace TrainComponentManagement.Application.DTOs;

public class CreateComponentDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unique number is required")]
    [StringLength(50, ErrorMessage = "Unique number cannot exceed 50 characters")]
    public string UniqueNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "CanAssignQuantity is required")]
    public bool CanAssignQuantity { get; set; }
}


