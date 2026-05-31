using System;

namespace DataAccessLayer.Entities
{
    public class Document
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Subject { get; set; }
        public DateTime UploadDate { get; set; }
    }
}
