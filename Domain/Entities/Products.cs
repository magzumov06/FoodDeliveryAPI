namespace Domain.Entities;

public class Products:BaseEntities
{
    public string  Name{get;set;}
    public string  Description{get;set;}
    public decimal  Price{get;set;}
    public int    CategoryId{get;set;}
    public bool IsAvailable{get;set;}
}