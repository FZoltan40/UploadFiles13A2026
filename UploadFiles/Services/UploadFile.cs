using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FilestoreContext _context;

        public UploadFile(FilestoreContext context)
        {
            _context = context;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
