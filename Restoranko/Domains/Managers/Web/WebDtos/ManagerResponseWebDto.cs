using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Web.WebDtos;

public sealed record ManagerResponseWebDto(Guid Id, string Email, string FullName, ManagerType ManagerType, string PhoneNumber);
