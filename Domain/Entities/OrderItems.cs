namespace Domain.Entities;

public class OrderItems:BaseEntities
{
    public int OrderId{get;set;}
    public int ProductId{get;set;}
    public int Quantity{get;set;}
    public decimal UnitPrice{get;set;}
}