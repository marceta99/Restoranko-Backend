using Restoranko.Domains.Chains.Dtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Ports.Input;

public interface IChainService
{
    Task<IReadOnlyList<ChainListItemResponseDto>> ListChains();

    Task<Result<ChainListItemResponseDto>> GetChainDetails(Guid chainId);

    Task<Result<ChainListItemResponseDto>> GetCurrentChain(Guid userId);

    Task<Result<ChainListItemResponseDto>> CreateChain(string name, ChainLogoUploadDto? logo, string adminEmail);

    Task<Result> ResendInvite(Guid chainId);

    Task<Result> DeleteChain(Guid chainId);
}
