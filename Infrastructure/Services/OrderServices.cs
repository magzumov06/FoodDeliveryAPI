using System.Net;
using Dapper;
using Domain.DTOs.OrderDto;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responces;

namespace Infrastructure.Services;

public class OrderServices(DataContext context):IOrderServices
{
    public async Task<Responce<string>> AddOrder(CreateOrdersDto order)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            insert into Orders(CustomerId,OrderDate,TotalAmount,StatusId,CourierId,CreatedDate,UpdatedDate)
            values(@CustomerId,@OrderDate,@TotalAmount,@StatusId,@CourierId,@CreatedDate,@UpdatedDate)
";
            var effect = await connect.ExecuteAsync(query, new
            {
                CustomerId = order.CustomerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = order.TotalAmount,
                StatusId = order.StatusId,
                CourierId = order.CourierId,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.Created,"Order Added")
                : new Responce<string>(HttpStatusCode.BadRequest,"Order Not Added");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> UpdateOrder(UpdateOrdesDto order)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            update Orders set CustomerId=@CustomerId,OrderDate=@OrderDate,TotalAmount=@TotalAmount,StatusId=@StatusId,CourierId=@CourierId,UpdatedDate=@UpdatedDate
            where Id=@Id;
";
            var effect = await connect.ExecuteAsync(query, new
            {
                Id=order.Id,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                StatusId = order.StatusId,
                CourierId = order.CourierId,
                UpdatedDate = DateTime.UtcNow
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.OK,"Order Updated")
                : new Responce<string>(HttpStatusCode.BadRequest,"Order Not Updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> DeleteOrder(int Id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            delete from Orders where Id=@Id;
";
            var effect=await connect.ExecuteAsync(query, new
            {
                Id = Id
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.OK,"Order Deleted")
                : new Responce<string>(HttpStatusCode.BadRequest,"Order Not Deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetOrderDto>>> ListOrders()
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Orders
";
            var res=(await connect.QueryAsync<Orders>(query)).ToList();
            List<GetOrderDto> orders = new List<GetOrderDto>();
            foreach (var o in res)
            {
                var order = new GetOrderDto()
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    TotalAmount = o.TotalAmount,
                    StatusId = o.StatusId,
                    CourierId = o.CourierId,
                    UpdateDate = o.UpdateDate,
                    CreateDate = o.CreateDate
                };
                orders.Add(order);
            }
            return orders.Any()
                ? new Responce<List<GetOrderDto>>(orders)
                : new Responce<List<GetOrderDto>>(HttpStatusCode.NotFound,"Order Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetOrderDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<GetOrderDto>> FindOrder(int Id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Orders where Id=@Id;";
            var res = await connect.QueryFirstOrDefaultAsync<Orders>(query, new { Id = Id });
            if (res == null)
            {
                return new Responce<GetOrderDto>(HttpStatusCode.NotFound,"Order Not Found");
            }
            var order = new GetOrderDto()
            {
                Id = res.Id,
                CustomerId = res.CustomerId,
                TotalAmount = res.TotalAmount,
                StatusId = res.StatusId,
                CourierId = res.CourierId,
                UpdateDate = res.UpdateDate,
                CreateDate = res.CreateDate
            };
            return new Responce<GetOrderDto>(order);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetOrderDto>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetOrderDto>>> FindOrdersByCustomer(int customerId)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Orders where customerId=@CustomerId;";
            var res =(await connect.QueryAsync<Orders>(query, new { CustomerId = customerId })).ToList();
            List<GetOrderDto> orders = [];
            foreach (var o in res)
            {
                var order = new GetOrderDto()
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    TotalAmount = o.TotalAmount,
                    StatusId = o.StatusId,
                    CourierId = o.CourierId,
                    UpdateDate = o.UpdateDate,
                    CreateDate = o.CreateDate
                };
                orders.Add(order);
            }
            return orders.Any()
                ? new Responce<List<GetOrderDto>>(orders)
                : new Responce<List<GetOrderDto>>(HttpStatusCode.NotFound,"Order Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetOrderDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetOrderDto>>> FindOrdersByStatus(int statusId)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Orders where statusId=@StatusId;";
            var res =( await connect.QueryAsync<Orders>(query, new { StatusId = statusId })).ToList();
            List<GetOrderDto> orders = [];
            foreach (var o in res)
            {
                var order = new GetOrderDto()
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    TotalAmount = o.TotalAmount,
                    StatusId = o.StatusId,
                    CourierId = o.CourierId,
                    UpdateDate = o.UpdateDate,
                    CreateDate = o.CreateDate
                };
                orders.Add(order);
            }
            return orders.Any()
                ? new Responce<List<GetOrderDto>>(orders)
                : new Responce<List<GetOrderDto>>(HttpStatusCode.NotFound,"Order Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetOrderDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetOrderDto>>> ListOrdersByCourier(int courierId)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query=@"
            select * from Orders where courierId=@CourierId;";
            var res=( await connect.QueryAsync<Orders>(query, new { CourierId = courierId })).ToList();
            List<GetOrderDto> orders = [];
            foreach (var o in res)
            {
                var order = new GetOrderDto()
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    TotalAmount = o.TotalAmount,
                    StatusId = o.StatusId,
                    CourierId = o.CourierId,
                    UpdateDate = o.UpdateDate,
                    CreateDate = o.CreateDate
                };
                orders.Add(order);
            }
            return orders.Any()
                ? new Responce<List<GetOrderDto>>(orders)
                : new Responce<List<GetOrderDto>>(HttpStatusCode.NotFound,"Order Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetOrderDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }
}