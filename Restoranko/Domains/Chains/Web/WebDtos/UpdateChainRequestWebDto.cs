using Microsoft.AspNetCore.Http;

namespace Restoranko.Domains.Chains.Web.WebDtos;

public sealed record UpdateChainRequestWebDto(string Name, IFormFile? Logo);
