using DataAccessLayer.Entities;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public interface IDocumentService
    {
        Task<IEnumerable<Document>> GetAllDocumentsAsync();
        Task UploadDocumentAsync(string fileName, string subject, Stream fileStream);
    }
}
