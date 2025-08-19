namespace Domain.DTOs.OrderDto;

public class UpdateOrdesDto
{
    public int Id{get;set;}
    public int CustomerId{get;set;}
    public DateTime OrderDate{get;set;}
    public decimal TotalAmount{get;set;}
    public int StatusId{get;set;}
    public int CourierId{get;set;}
}