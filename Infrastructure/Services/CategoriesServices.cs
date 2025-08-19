using System.Net;
using Dapper;
using Domain.DTOs.CtegoriesDto;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responces;

namespace Infrastructure.Services;

public class CategoriesServices(DataContext context):ICategoriesServices
{
    public async Task<Responce<string>> AddCategory(CreateCategoriesDto category)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            insert into Categories(Name,CreateDate,UpdateDate)
            values(@Name,@CreateDate,@UpdateDate);
";
            var effect = await connect.ExecuteAsync(query, new
            {
                Name = category.Name,
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.Created,"Category Added")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Added");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> UpdateCategory(UpdateCategoriesDto category)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            update Categories set Name=@Name,UpdateDate=@UpdateDate 
            where Id=@Id;";
            var effect = await connect.ExecuteAsync(query, new
            {
                Id = category.Id,
                Name = category.Name,
                UpdateDate = DateTime.UtcNow,
                CreateDate = DateTime.UtcNow
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.OK,"Category Updated")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Updated");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> DeleteCategory(int id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            delete from Categories where Id=@Id;";
            var effect = await connect.ExecuteAsync(query, new { Id = id });
            return effect>0
                ? new Responce<string>(HttpStatusCode.OK,"Category Deleted")
                : new Responce<string>(HttpStatusCode.BadRequest,"Category Not Deleted");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetCategoriesDto>>> ListCategories()
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Categories;";
            var res =(await connect.QueryAsync<Categories>(query)).ToList();
            List<GetCategoriesDto> categories = [];
            foreach (var c in res)
            {
                var category = new GetCategoriesDto()
                {
                    Id = c.Id,
                    Name = c.Name,
                    CreateDate = c.CreateDate,
                    UpdateDate = c.UpdateDate
                };
                categories.Add(category);
            }
            return categories.Any()
                ? new Responce<List<GetCategoriesDto>>(categories)
                :new  Responce<List<GetCategoriesDto>>(HttpStatusCode.NotFound,"Category Not Found");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetCategoriesDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<GetCategoriesDto>> FindCategory(int Id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Categories where Id=@Id;";
            var effect =await connect.QueryFirstOrDefaultAsync<Categories>(query, new { Id = Id });
            if (effect == null)
            {
                return new Responce<GetCategoriesDto>(HttpStatusCode.NotFound,"Category Not Found");
            }
            var category = new GetCategoriesDto()
            {
                Id = effect.Id,
                Name = effect.Name,
                CreateDate = effect.CreateDate,
                UpdateDate = effect.UpdateDate
            };
            return new Responce<GetCategoriesDto>(category);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetCategoriesDto>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }
}