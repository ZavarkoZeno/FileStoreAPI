namespace FileStoreAPI.Services.interfaces
{
    public interface IFileStore
    {
        Task<Object> UploadAsync(IFormFile formFile);
        Task<Object> DownloadAsync(Guid id);
    }
}
