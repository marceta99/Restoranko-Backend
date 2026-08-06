using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;

public interface IStorageService
{
    Task<Result<string>> Upload(Stream fileStream, string fileName, string folder);
}
