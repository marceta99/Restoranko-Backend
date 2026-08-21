using Restoranko.Domains.Chains.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Ports.Input;

public interface IChainService
{
    Task<IReadOnlyList<ChainListItemModelDto>> ListChains();

    Task<Result<ChainListItemModelDto>> GetChainDetails(Guid chainId);

    Task<Result<ChainListItemModelDto>> GetCurrentChain(Guid userId);

    Task<Result<ChainListItemModelDto>> CreateChain(CreateChainModelDto request);

    Task<Result<ChainListItemModelDto>> UpdateChain(Guid userId, UpdateChainModelDto request);

    Task<Result> ResendInvite(Guid chainId);

    Task<Result> DeleteChain(Guid chainId);
}
