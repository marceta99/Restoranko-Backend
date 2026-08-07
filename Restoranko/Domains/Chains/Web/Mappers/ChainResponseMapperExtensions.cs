using Restoranko.Domains.Chains.Domain.DomainModelDtos;
using Restoranko.Domains.Chains.Web.WebDtos;

namespace Restoranko.Domains.Chains.Web.Mappers;

public static class ChainResponseMapperExtensions
{
    public static ChainListItemResponseWebDto ToChainListItemResponseWebDto(this ChainListItemModelDto chainListItemModelDto) =>
        new(
            chainListItemModelDto.Id,
            chainListItemModelDto.Name,
            chainListItemModelDto.LogoUrl,
            chainListItemModelDto.AdminEmail,
            chainListItemModelDto.AdminAccountStatus,
            chainListItemModelDto.RestaurantCount);
}
