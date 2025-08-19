using Domain.DTOs.StatusesDto;
using Infrastructure.Responces;

namespace Infrastructure.Interfaces;

public interface IStatusesServices
{
    Task<Responce<string>>AddStatus(CreateStatusesDto status);
    Task<Responce<string>>UpdateStatus(UpdateStatusesDto status);
    Task<Responce<List<GetStatusesDto>>> ListStatuses();
    Task<Responce<GetStatusesDto>> FindStatus(int id);
}