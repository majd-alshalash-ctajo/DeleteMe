namespace MarkaziaUpload.Services
{
    public interface IUpload
    {
        public Task<string> UploadAsync(string filePath, string filename, string keyName, string? contentType = null);
    }
}
