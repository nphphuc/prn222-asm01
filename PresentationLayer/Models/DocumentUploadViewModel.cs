using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class DocumentUploadViewModel
    {
        [Required(ErrorMessage = "Please select a file.")]
        [Display(Name = "Document File (PDF, DOCX)")]
        public IFormFile File { get; set; }

        [Required(ErrorMessage = "Please enter the subject.")]
        [Display(Name = "Subject / Chapter")]
        public string Subject { get; set; }
    }
}
