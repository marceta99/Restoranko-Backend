using Microsoft.AspNetCore.Http;

namespace Restoranko.Domains.Chains.Web.WebDtos;

public sealed record CreateChainRequestWebDto(string Name, IFormFile? Logo, string AdminEmail, string AdminPhoneNumber);
