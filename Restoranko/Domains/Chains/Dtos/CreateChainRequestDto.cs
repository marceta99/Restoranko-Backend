namespace Restoranko.Domains.Chains.Dtos;

public sealed record CreateChainRequestDto(string Name, string? LogoUrl, string AdminEmail);
