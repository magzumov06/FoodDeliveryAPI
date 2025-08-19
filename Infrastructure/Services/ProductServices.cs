using System.Net;
using Dapper;
using Domain.DTOs.ProductDto;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responces;

namespace Infrastructure.Services;

public class ProductServices(DataContext context):IProductServices
{
    public async Task<Responce<string>> AddProduct(CreateProductDto product)
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query = @"
            insert into Products(Name,Description,Price,CategoryId,IsAvailable,CreateDate,UpdateDate)
            values(@Name,@Description,@Price,@CategoryId,@IsAvailable,@CreateDate,@UpdateDate)
";
            var effect = await conect.ExecuteAsync(query, new
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                IsAvailable = product.IsAvailable,
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            });
            return effect > 0
                ? new Responce<string>(HttpStatusCode.Created,"Product successfully created")
                : new Responce<string>(HttpStatusCode.BadRequest,"Product not created");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }

    public async Task<Responce<string>> UpdateProduct(UpdateProductDto product)
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query = @"
            update Products set Name=@Name, Description=@Description,Price=@Price,CategoryId=@CategoryId,IsAvailable=@IsAvailable,UpdateDate=@UpdateDate
            where Id=@Id;
";
            var effect = await conect.ExecuteAsync(query, new
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                IsAvailable = product.IsAvailable,
                UpdateDate = DateTime.UtcNow,
                Id = product.Id
            });
            return effect > 0
                ? new Responce<string>(HttpStatusCode.OK, "Product successfully updated")
                : new Responce<string>(HttpStatusCode.BadRequest, "Product not updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }

    public async Task<Responce<string>> DeleteProduct(int Id)
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query = @"
            delete from Products where Id=@Id;
";
            var effect = await conect.ExecuteAsync(query, new { Id = Id });
            return effect > 0
                ? new Responce<string>(HttpStatusCode.OK, "Product successfully deleted")
                : new Responce<string>(HttpStatusCode.BadRequest, "Product not deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<string>(HttpStatusCode.InternalServerError, "Internal server error");
        }
    }

    public async Task<Responce<List<GetProductDto>>> ListProducts()
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query= @"
            select * from Products order by Id;";
            var res=( await conect.QueryAsync<Products>(query)).ToList();
            List<GetProductDto> products = new();
            foreach (var p in res)
            {
                var product = new GetProductDto()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    IsAvailable = p.IsAvailable,
                    UpdateDate = p.UpdateDate,
                    CreateDate = p.CreateDate
                };
                products.Add(product);
            }
            return  products.Any() 
                ?new Responce<List<GetProductDto>>(products)
                : new Responce<List<GetProductDto>>(HttpStatusCode.NotFound, "Product not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }

    public async Task<Responce<GetProductDto>> FindProduct(int Id)
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query = @"
            select * from Products where Id=@Id;
";
            var res = await conect.QueryFirstOrDefaultAsync<Products>(query, new { id = Id });
            if (res == null)
            {
                return new Responce<GetProductDto>(HttpStatusCode.NotFound, "Product not found");
            }
            var product = new GetProductDto()
            {
                Id = res.Id,
                Name = res.Name,
                Description = res.Description,
                Price = res.Price,
                CategoryId = res.CategoryId,
                IsAvailable = res.IsAvailable,
                UpdateDate = res.UpdateDate,
                CreateDate = res.CreateDate
            };
            return new Responce<GetProductDto>(product);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new  Responce<GetProductDto>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }

    public async Task<Responce<List<GetProductDto>>> FindProductsByCategories(int categoryId)
    {
        try
        {
            await using var conect = context.GetConnection();
            const string query = @"
            select * from Products where CategoryId=@CategoryId;
";
            var res = ( await conect.QueryAsync<Products>(query, new { CategoryId = categoryId })).ToList();
            List<GetProductDto> products = [];
            foreach (var p in res)
            {
                var product = new GetProductDto()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    IsAvailable = p.IsAvailable,
                    UpdateDate = p.UpdateDate,
                    CreateDate = p.CreateDate
                };
                products.Add(product);
            }
            return products.Any()
                ?new Responce<List<GetProductDto>>(products)
                : new Responce<List<GetProductDto>>(HttpStatusCode.NotFound, "Product not found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetProductDto>>(HttpStatusCode.InternalServerError,"Internal server error");
        }
    }
}