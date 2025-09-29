using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LMS.API.DTOs;
using LMS.API.Services;
using System.Security.Claims;

namespace LMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;

        public CertificatesController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        [HttpGet("my-certificates")]
        [Authorize(Roles = "Trainee")]
        public async Task<ActionResult<List<CertificateDto>>> GetMyCertificates()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var certificates = await _certificateService.GetUserCertificatesAsync(currentUserId);
                return Ok(certificates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving certificates." });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CertificateDto>> GetCertificate(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                var certificate = await _certificateService.GetCertificateByIdAsync(id);
                
                if (certificate == null)
                {
                    return NotFound(new { message = "Certificate not found." });
                }

                // Users can only view their own certificates unless they are admin
                if (currentUserRole != "Admin" && certificate.UserId != currentUserId)
                {
                    return Forbid();
                }

                return Ok(certificate);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the certificate." });
            }
        }

        [HttpGet("{id}/download")]
        public async Task<ActionResult> DownloadCertificate(int id)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                var certificate = await _certificateService.GetCertificateByIdAsync(id);
                
                if (certificate == null)
                {
                    return NotFound(new { message = "Certificate not found." });
                }

                // Users can only download their own certificates unless they are admin
                if (currentUserRole != "Admin" && certificate.UserId != currentUserId)
                {
                    return Forbid();
                }

                if (string.IsNullOrEmpty(certificate.FilePath) || !System.IO.File.Exists(certificate.FilePath))
                {
                    // Generate PDF if it doesn't exist
                    var pdfBytes = await _certificateService.GenerateCertificatePdfAsync(certificate);
                    
                    var fileName = $"certificate_{certificate.Id}_{certificate.CertificateNumber}.pdf";
                    var filePath = Path.Combine("wwwroot", "certificates", fileName);
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                    await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

                    return File(pdfBytes, "application/pdf", fileName);
                }

                var existingPdfBytes = await System.IO.File.ReadAllBytesAsync(certificate.FilePath);
                var downloadFileName = $"certificate_{certificate.CertificateNumber}.pdf";
                
                return File(existingPdfBytes, "application/pdf", downloadFileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while downloading the certificate." });
            }
        }

        [HttpPost("generate")]
        [Authorize(Roles = "Admin,Trainer")]
        public async Task<ActionResult<CertificateDto>> GenerateCertificate([FromBody] GenerateCertificateDto generateCertificateDto)
        {
            try
            {
                var certificate = await _certificateService.GenerateCertificateAsync(generateCertificateDto);
                return Ok(certificate);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating the certificate." });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteCertificate(int id)
        {
            try
            {
                var success = await _certificateService.DeleteCertificateAsync(id);
                
                if (!success)
                {
                    return NotFound(new { message = "Certificate not found." });
                }

                return Ok(new { message = "Certificate deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the certificate." });
            }
        }
    }
}
