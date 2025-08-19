using System.Net;
using Dapper;
using Domain.DTOs.StatusesDto;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Infrastructure.Responces;

namespace Infrastructure.Services;

public class StatusesServices(DataContext context):IStatusesServices
{
    public async Task<Responce<string>> AddStatus(CreateStatusesDto status)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            insert into Statuses(Name,CreateDate,UpdateDate)
            values(@Name,@CreateDate,@UpdateDate);
";
            var effect = await connect.ExecuteAsync(query, new
            {
                name = status.Name,
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.Created,"Status successfully added.")
                : new Responce<string>(HttpStatusCode.NotFound,"Status not found.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<string>> UpdateStatus(UpdateStatusesDto status)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            update Statuses set Name=@name,UpdateDate=@updateDate where Id=@id;";
            var effect = await connect.ExecuteAsync(query, new
            {
                name = status.Name,
                UpdateDate = DateTime.UtcNow,
                Id = status.Id
            });
            return effect>0
                ? new Responce<string>(HttpStatusCode.OK,"Status successfully updated.")
                : new Responce<string>(HttpStatusCode.NotFound,"Status not found.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<string>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<List<GetStatusesDto>>> ListStatuses()
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Statuses;";
            var res=(await connect.QueryAsync<Statuses>(query)).ToList();
            List<GetStatusesDto> statuses = new();
            foreach (var s in res)
            {
                var status = new GetStatusesDto()
                {
                    Id = s.Id,
                    Name = s.Name,
                    CreateDate = s.CreateDate,
                    UpdateDate = s.UpdateDate
                };
                statuses.Add(status);
            }

            return statuses.Any()
                ? new Responce<List<GetStatusesDto>>(statuses)
                : new Responce<List<GetStatusesDto>>(HttpStatusCode.NotFound,"Status not found.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<List<GetStatusesDto>>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }

    public async Task<Responce<GetStatusesDto>> FindStatus(int id)
    {
        try
        {
            await using var connect = context.GetConnection();
            const string query = @"
            select * from Statuses where id=@Id;
";
            var res = await connect.QueryFirstOrDefaultAsync<Statuses>(query, new { Id = id });
            if (res == null)
            {
                return new Responce<GetStatusesDto>(HttpStatusCode.NotFound,"Status not found.");
            }
            var status = new GetStatusesDto()
            {
                Id = res.Id,
                Name = res.Name,
                CreateDate = res.CreateDate,
                UpdateDate = res.UpdateDate
            };
            return new Responce<GetStatusesDto>(status);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return new Responce<GetStatusesDto>(HttpStatusCode.InternalServerError,"Internal Server Error");
        }
    }
}