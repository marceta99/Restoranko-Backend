using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.Managers.Web.WebDtos;

namespace Restoranko.Domains.Managers.Web.Mappers;

public static class ManagerRequestMapperExtensions
{
    public static CreateManagerModelDto ToCreateManagerModelDto(this CreateManagerRequestWebDto request) =>
        new(request.Email, request.FullName, request.ManagerType, request.PhoneNumber);
}
