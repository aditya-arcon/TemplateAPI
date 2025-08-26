namespace TemplateAPI.Models.DTOs
{
    public class TemplateCreateDto
    {
        public int TemplateID { get; set; }
        public string TemplateName { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool AllowDocumentUpload { get; set; }
        public bool AllowCameraCapture { get; set; }
        public bool IsActive { get; set; }

        // Relationships
        public User Creator { get; set; }    // one user creates many templates
        public ICollection<Field> Fields { get; set; }  // one template has many fields
    }
}
