using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;

public static class StorageErrors
{
    public static Error UploadFailed =>
        Error.Unexpected(StorageErrorCodes.UploadFailed, "Failed to upload file. Please try again.");

    public static Error InvalidFileType =>
        Error.Validation(StorageErrorCodes.InvalidFileType, "File must be a PNG or JPEG image.");

    public static Error FileTooLarge =>
        Error.Validation(StorageErrorCodes.FileTooLarge, "File must be smaller than 5MB.");
}
