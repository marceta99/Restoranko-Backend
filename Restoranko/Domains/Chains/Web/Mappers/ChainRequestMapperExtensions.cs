using Restoranko.Domains.Chains.Domain.DomainModelDtos;
using Restoranko.Domains.Chains.Web.WebDtos;

namespace Restoranko.Domains.Chains.Web.Mappers;

public static class ChainRequestMapperExtensions
{
    public static CreateChainModelDto ToCreateChainModelDto(this CreateChainRequestWebDto request)
    {
        ChainLogoUploadModelDto? logo = request.Logo is null
            ? null
            : new ChainLogoUploadModelDto(request.Logo.OpenReadStream(), request.Logo.FileName, request.Logo.ContentType, request.Logo.Length);

        return new CreateChainModelDto(request.Name, logo, request.AdminEmail, request.AdminPhoneNumber);
    }

    public static UpdateChainModelDto ToUpdateChainModelDto(this UpdateChainRequestWebDto request)
    {
        ChainLogoUploadModelDto? logo = request.Logo is null
            ? null
            : new ChainLogoUploadModelDto(request.Logo.OpenReadStream(), request.Logo.FileName, request.Logo.ContentType, request.Logo.Length);

        return new UpdateChainModelDto(request.Name, logo);
    }
}
