using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TemplateAPI.Models
{
    public class Template
    {
        [Key]
        public int TemplateID { get; set; }

        [Required]
        public string TemplateName { get; set; } = string.Empty;

        public int? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool AllowDocumentUpload { get; set; }
        public bool AllowCameraCapture { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("CreatedBy")]
        public User? Creator { get; set; }    // one user creates many templates

        public ICollection<Field> Fields { get; set; } = new List<Field>();  // one template has many fields
    }

    public class Field
    {
        [Key]
        public int FieldID { get; set; }

        [ForeignKey("Template")]
        public int TemplateID { get; set; }

        [Required]
        public string FieldName { get; set; } = string.Empty;

        [Required]
        public string FieldType { get; set; } = string.Empty; // text, number, date etc.

        public bool IsRequired { get; set; }

        [JsonIgnore]
        public Template? Template { get; set; }
    }

    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
