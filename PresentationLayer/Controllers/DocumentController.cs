using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
using ServiceLayer;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    public class DocumentController : Controller
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        public async Task<IActionResult> Index()
        {
            var documents = await _documentService.GetAllDocumentsAsync();
            return View(documents);
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(DocumentUploadViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.File != null && model.File.Length > 0)
                {
                    using (var stream = model.File.OpenReadStream())
                    {
                        await _documentService.UploadDocumentAsync(model.File.FileName, model.Subject, stream);
                    }
                    TempData["SuccessMessage"] = "Document uploaded successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("File", "The file is empty.");
            }
            return View(model);
        }
    }
}
