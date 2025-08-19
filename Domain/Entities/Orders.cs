namespace Domain.Entities;

public class Orders:BaseEntities
{
    public int CustomerId{get;set;}
    public DateTime OrderDate{get;set;}
    public decimal TotalAmount{get;set;}
    public int StatusId{get;set;}
    public int CourierId{get;set;}
}