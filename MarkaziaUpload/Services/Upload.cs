
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace MarkaziaUpload.Services
{
    public class Upload : IUpload
    {
        private readonly AmazonS3Client _client;
        private readonly DigitalOceanOptions _options;
        public Upload(IOptions<DigitalOceanOptions> options) {
            _options = options.Value;
            var config = new AmazonS3Config
            {
                ServiceURL = _options.EndpointUrl,
                ForcePathStyle = true
            };

            _client = new AmazonS3Client(_options.AccessKey, _options.SecretKey, config);


        }
        public async Task<string> UploadAsync(string filePath,string filename , string keyName, string? contentType = null)
        {

            // clean up path
            var fixedPath = keyName.Replace("#", "").Replace("?", "")+ filename.Replace("#", "").Replace("?", "");

            try
            {
                // check if exists and delete
                try
                {
                    await _client.GetObjectMetadataAsync(_options.BucketName, fixedPath);
                    await _client.DeleteObjectAsync(_options.BucketName, fixedPath);
                }
                catch (AmazonS3Exception e)
                {
                    if (e.StatusCode != System.Net.HttpStatusCode.NotFound)
                        throw;
                }

                // upload
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                var putRequest = new PutObjectRequest
                {
                    BucketName = _options.BucketName,
                    Key = fixedPath,
                    InputStream = fs,
                    
                    ContentType = contentType ?? "application/octet-stream",
                    CannedACL = S3CannedACL.PublicRead
                };

                // Add metadata explicitly
                putRequest.Metadata.Add("x-amz-meta-my-key", "cookies-bis-storage");
                putRequest.Metadata.Add("Content-Type", contentType ?? "application/octet-stream");

                var a= await _client.PutObjectAsync(putRequest);
                

                return $"https://Markazia URL SHOULD BE HERE .fra1.cdn.digitaloceanspaces.com/{_options.BucketName}/{fixedPath}";
            }
            catch (Exception ex)
            {
                throw new Exception("Error uploading file", ex);
            }
        }

    }
}
