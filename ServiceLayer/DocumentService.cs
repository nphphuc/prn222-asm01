using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        
        // This is a dummy path for demo. In a real app, you'd configure this properly.
        private readonly string _uploadDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public DocumentService(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
            
            if (!Directory.Exists(_uploadDirectory))
            {
                Directory.CreateDirectory(_uploadDirectory);
            }
        }

        public async Task<IEnumerable<Document>> GetAllDocumentsAsync()
        {
            return await _documentRepository.GetAllAsync();
        }

        public async Task UploadDocumentAsync(string fileName, string subject, Stream fileStream)
        {
            // Optional: Chunker & embed could be called here as part of RBL module,
            // but for Document Management flow, we just save and record.
            
            var uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(_uploadDirectory, uniqueFileName);

            using (var fileStreamOutput = new FileStream(filePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(fileStreamOutput);
            }

            var document = new Document
            {
                FileName = fileName,
                FilePath = $"/uploads/{uniqueFileName}",
                Subject = subject,
                UploadDate = DateTime.Now
            };

            await _documentRepository.AddAsync(document);
        }
    }
}
