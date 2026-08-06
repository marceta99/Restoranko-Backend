using Microsoft.AspNetCore.Http;

namespace Restoranko.Domains.Chains.Dtos;

public sealed record CreateChainRequestDto(string Name, IFormFile? Logo, string AdminEmail);
