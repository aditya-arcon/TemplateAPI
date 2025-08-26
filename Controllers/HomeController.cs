using TemplateAPI.Data;
using TemplateAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TemplateAPI.Models.DTOs; // for TemplateCreateDto

namespace TemplateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemplatesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TemplatesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplates()
        {
            var templates = await _context.Templates
                .Include(t => t.Creator)
                .ToListAsync();
            return Ok(templates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemplate([FromBody] Template template)
        {
            template.CreatedAt = DateTime.UtcNow;
            template.LastUpdated = DateTime.UtcNow;

            _context.Templates.Add(template);
            await _context.SaveChangesAsync();
            return Ok(template);
        }


        // ✅ Optional: Get single template by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTemplate(int id)
        {
            var template = await _context.Templates
                .Include(t => t.Creator)
                .FirstOrDefaultAsync(t => t.TemplateID == id);

            if (template == null)
            {
                return NotFound();
            }

            return Ok(template);
        }
    }
}
