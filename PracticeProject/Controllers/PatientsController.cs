using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticeProject.Data;
using PracticeProject.Model;
using PracticeProject.Services;
using System.Collections.Generic;


namespace PracticeProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly DatabaseContext _context;
        private readonly IWebHostEnvironment _env;

        public PatientsController(DatabaseContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost("AddPatients")]
        public async Task<IActionResult> AddPatients([FromBody] Patients patient,Guid id)
        {
            if (patient == null)
                return BadRequest("Invalid patient data.");

            patient.UId = id;
            await _context.Patients.AddAsync(patient);
            await _context.SaveChangesAsync();

            return Ok(patient); 
        }


        [HttpPut("UpdatePatients/{id}")]
        public async Task<IActionResult> UpdatePatients(int id, [FromBody] Patients patient)
        {
            if (patient == null || patient.Id != id)
                return BadRequest("Invalid patient data.");

            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();

            return Ok(patient);
        }




        [HttpGet("GetAllPatients")]
        public async Task<IActionResult> GetAllPatients(Guid id)
        {
            var patients = await _context.Patients.Where(x => x.UId == id).ToListAsync();
            return Ok(patients);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatientById(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { Error = "No file uploaded" });

                // Ensure wwwroot exists
                var rootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var folderPath = Path.Combine(rootPath, "images");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Generate unique filename
                var uniqueFileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(folderPath, uniqueFileName);

                // Save file
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Always force HTTP
                var host = Request.Host.HasValue ? Request.Host.Value : "localhost:7208";
                var fileUrl = $"https://{host}/images/{uniqueFileName}";

                return Ok(new
                {
                    Url = fileUrl,
                    FileName = uniqueFileName,
                    UploadedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "File upload failed", Details = ex.Message });
            }
        }




    }
}
