using Minio;
using Minio.DataModel.Args;

namespace Mottu.Infrastructure.Storage;

public interface IObjectStorage
{
    Task<string> UploadAsync(string bucket, string objectName, Stream data, string contentType, CancellationToken ct);
    Task EnsureBucketAsync(string bucket, CancellationToken ct);
}

public class MinioStorage : IObjectStorage
{
    private readonly IMinioClient _client;
    public MinioStorage(IMinioClient client) => _client = client;

    public async Task EnsureBucketAsync(string bucket, CancellationToken ct)
    {
        var exists = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucket), ct);
        if (!exists)
            await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucket), ct);
    }

    public async Task<string> UploadAsync(string bucket, string objectName, Stream data, string contentType, CancellationToken ct)
    {
        await EnsureBucketAsync(bucket, ct);
        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(bucket)
            .WithObject(objectName)
            .WithStreamData(data)
            .WithObjectSize(data.Length)
            .WithContentType(contentType), ct);

        // URL simples (MinIO local)
        return $"http://localhost:9000/{bucket}/{objectName}";
    }
}