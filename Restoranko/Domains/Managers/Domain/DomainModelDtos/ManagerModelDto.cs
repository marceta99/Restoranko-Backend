using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Domain.DomainModelDtos;

public sealed record ManagerModelDto(Guid Id, string Email, string FullName, ManagerType ManagerType, string PhoneNumber);
