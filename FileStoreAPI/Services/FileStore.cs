using FileStoreAPI.Services.interfaces;

namespace FileStoreAPI.Services
{
    public interface FileStore : IFileStore
    {
        public Task<Object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }

        public Task<Object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
