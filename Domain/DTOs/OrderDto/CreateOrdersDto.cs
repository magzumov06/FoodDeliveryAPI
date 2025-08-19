namespace Domain.DTOs.OrderDto;

public class CreateOrdersDto
{
    public int CustomerId{get;set;}
    public decimal TotalAmount{get;set;}
    public int StatusId{get;set;}
    public int CourierId{get;set;}  
}