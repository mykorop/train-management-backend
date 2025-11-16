using System.ComponentModel.DataAnnotations;

namespace TrainComponentManagement.Application.DTOs;

public class AssignQuantityDto
{
    [Required(ErrorMessage = "Quantity is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer")]
    public int Quantity { get; set; }
}


