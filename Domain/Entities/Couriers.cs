namespace Domain.Entities;

public class Couriers:BaseEntities
{
    public string FirstName{get;set;}
    public string LastName{get;set;}
    public string Phone{get;set;}
    public bool IsAvailable{get;set;}
}