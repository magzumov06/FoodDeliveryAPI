namespace Domain.DTOs.StatusesDto;

public class GetStatusesDto:UpdateStatusesDto
{
    public DateTime CreateDate{get;set;}
    public DateTime UpdateDate{get;set;}
}