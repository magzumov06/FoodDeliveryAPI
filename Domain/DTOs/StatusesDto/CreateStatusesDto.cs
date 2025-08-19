using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.StatusesDto;

public class CreateStatusesDto
{
    [Required]
    public required string Name{get;set;}
}