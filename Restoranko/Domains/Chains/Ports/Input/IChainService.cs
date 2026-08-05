using Restoranko.Domains.Chains.Dtos;

namespace Restoranko.Domains.Chains.Ports.Input;

public interface IChainService
{
    Task<IReadOnlyList<ChainListItemResponseDto>> ListChains();
}
