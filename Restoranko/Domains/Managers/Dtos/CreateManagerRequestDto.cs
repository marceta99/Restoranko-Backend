using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Dtos;

public sealed record CreateManagerRequestDto(string Email, string FullName, ManagerType ManagerType, string PhoneNumber);
