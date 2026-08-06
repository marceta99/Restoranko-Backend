using System.Net;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using Restoranko.Infrastructure.Settings;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;

public sealed class CloudinaryService : IStorageService
{
    private readonly CloudinaryDotNet.Cloudinary _cloudinary;
    private readonly string _environment;

    public CloudinaryService(IOptions<CloudinarySettings> settings)
    {
        var cloudinarySettings = settings.Value;
        var account = new Account(cloudinarySettings.CloudName, cloudinarySettings.ApiKey, cloudinarySettings.ApiSecret);
        _cloudinary = new CloudinaryDotNet.Cloudinary(account);
        _environment = cloudinarySettings.Environment;
    }

    public async Task<Result<string>> Upload(Stream fileStream, string fileName, string folder)
    {
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(fileName, fileStream),
            Folder = $"restoranko/{_environment}/{folder}"
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);

        if (uploadResult.StatusCode != HttpStatusCode.OK || uploadResult.SecureUrl is null)
        {
            return StorageErrors.UploadFailed;
        }

        return uploadResult.SecureUrl.ToString();
    }
}
