using Restoranko.Shared;

namespace Restoranko.Infrastructure.Domains.Cloudinary;

public interface IStorageService
{
    Task<Result<string>> Upload(Stream fileStream, string fileName);
}
