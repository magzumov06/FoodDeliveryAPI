using System.Net;
using Dapper;
using Domain.DTOs.CouriersDto;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responces;

namespace Infrastructure.Services;

public class CouriersServices(DataContext context):ICouriersServices
{
    public async Task<Responce<string>>AddCourier(CreateCouriersDto courier)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            insert into Couriers(FirstName,LastName,Phone,IsAvailable,CreateDate,UpdateDate)
            values (@FirstName,@LastName,@Phone,@IsAvailable,@CreateDate,@UpdateDate);
";
            var effect = await connect.ExecuteAsync(query, new
            {
                FirstName = courier.FirstName,
                LastName = courier.LastName,
                Phone = courier.Phone,
                IsAvailable = courier.IsAvailable,
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.Created,"Courier Added Successfully")
                :new Responce<string>(HttpStatusCode.BadRequest,"Courier Not Added");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> UpdateCourier(UpdateCouriersDto courier)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            update Couriers set  FirstName=@FirstName,Lastname=@LastName,Phone=@Phone,IsAvailable=@IsAvailable,UpdateDate=@UpdateDate
            where Id=@Id;
";
            var effect = await connect.ExecuteAsync(query, new
            {
                FirstName = courier.FirstName,
                LastName = courier.LastName,
                Phone = courier.Phone,
                IsAvailable = courier.IsAvailable,
                UpdateDate = DateTime.UtcNow,
                Id = courier.Id
            });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Courier Updated Successfully")
                :new Responce<string>(HttpStatusCode.BadRequest,"Courier Not Updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> DeleteCourier(int id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            delete from Couriers where Id=@Id;
";
            var effect = await connect.ExecuteAsync(query, new { Id = id });
            return effect>0
                ?new Responce<string>(HttpStatusCode.OK,"Courier Deleted Successfully")
                :new Responce<string>(HttpStatusCode.BadRequest,"Courier Not Deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetCouriersDto>>> ListCouriers()
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Couriers
";
            var res=(await connect.QueryAsync<Couriers>(query)).ToList();
            List<GetCouriersDto> couriers = [];
            foreach (var c in res)
            {
                var courier = new GetCouriersDto()
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Phone = c.Phone,
                    IsAvailable = c.IsAvailable,
                    CreateDate = c.CreateDate,
                    UpdateDate = c.UpdateDate
                };
                couriers.Add(courier);
            }
            return couriers.Any()
                ? new Responce<List<GetCouriersDto>>(couriers)
                : new Responce<List<GetCouriersDto>>(HttpStatusCode.NotFound,"Courier Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetCouriersDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<GetCouriersDto>> FindCourier(int id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Couriers where id=@Id;
";
            var effect =await connect.QueryFirstOrDefaultAsync<Couriers>(query, new { Id = id });
            if (effect == null)
            {
                return new Responce<GetCouriersDto>(HttpStatusCode.NotFound,"Courier Not Found");
            }
            var courier = new GetCouriersDto()
            {
                Id = effect.Id,
                FirstName = effect.FirstName,
                LastName = effect.LastName,
                Phone = effect.Phone,
                IsAvailable = effect.IsAvailable,
                CreateDate = effect.CreateDate,
                UpdateDate = effect.UpdateDate
            };
            return new Responce<GetCouriersDto>(courier);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetCouriersDto>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }
}