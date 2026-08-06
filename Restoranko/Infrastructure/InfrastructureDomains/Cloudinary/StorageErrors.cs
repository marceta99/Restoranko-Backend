using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;

public static class StorageErrors
{
    public static Error UploadFailed =>
        Error.Unexpected(StorageErrorCodes.UploadFailed, "Failed to upload file. Please try again.");
}
