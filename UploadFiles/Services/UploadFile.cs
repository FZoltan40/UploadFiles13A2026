using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _stream;

        public UploadFile(FilestoreContext context, MemoryStream stream)
        {
            _context = context;
            _stream = stream;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if (formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_stream);

                    var file = new UploadFiles.Models.File 
                    { 
                        FileData = _stream.ToArray(),
                        FileName = formFile.FileName,
                        ContentType = formFile.ContentType
                    };

                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new { message = "Sikeres feltöltés"};
                }

                return new { message = "Sikertelen feltöltés" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }
    }
}
