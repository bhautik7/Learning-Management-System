using Microsoft.EntityFrameworkCore;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LMS.API.Data;
using LMS.API.DTOs;
using LMS.API.Models;

namespace LMS.API.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly LMSDbContext _context;

        public CertificateService(LMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<CertificateDto>> GetUserCertificatesAsync(int userId)
        {
            var certificates = await _context.Certificates
                .Where(c => c.UserId == userId)
                .Include(c => c.Course)
                .Select(c => new CertificateDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    CourseId = c.CourseId,
                    CertificateNumber = c.CertificateNumber,
                    CourseTitle = c.CourseTitle,
                    UserFullName = c.UserFullName,
                    CompletedAt = c.CompletedAt,
                    IssuedAt = c.IssuedAt,
                    FilePath = c.FilePath,
                    DownloadUrl = $"/api/certificates/{c.Id}/download"
                })
                .OrderByDescending(c => c.IssuedAt)
                .ToListAsync();

            return certificates;
        }

        public async Task<CertificateDto?> GetCertificateByIdAsync(int id)
        {
            var certificate = await _context.Certificates
                .Where(c => c.Id == id)
                .Include(c => c.Course)
                .Select(c => new CertificateDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    CourseId = c.CourseId,
                    CertificateNumber = c.CertificateNumber,
                    CourseTitle = c.CourseTitle,
                    UserFullName = c.UserFullName,
                    CompletedAt = c.CompletedAt,
                    IssuedAt = c.IssuedAt,
                    FilePath = c.FilePath,
                    DownloadUrl = $"/api/certificates/{c.Id}/download"
                })
                .FirstOrDefaultAsync();

            return certificate;
        }

        public async Task<CertificateDto> GenerateCertificateAsync(GenerateCertificateDto generateCertificateDto)
        {
            // Check if certificate already exists
            var existingCertificate = await _context.Certificates
                .FirstOrDefaultAsync(c => c.UserId == generateCertificateDto.UserId && 
                                        c.CourseId == generateCertificateDto.CourseId);

            if (existingCertificate != null)
            {
                return new CertificateDto
                {
                    Id = existingCertificate.Id,
                    UserId = existingCertificate.UserId,
                    CourseId = existingCertificate.CourseId,
                    CertificateNumber = existingCertificate.CertificateNumber,
                    CourseTitle = existingCertificate.CourseTitle,
                    UserFullName = existingCertificate.UserFullName,
                    CompletedAt = existingCertificate.CompletedAt,
                    IssuedAt = existingCertificate.IssuedAt,
                    FilePath = existingCertificate.FilePath,
                    DownloadUrl = $"/api/certificates/{existingCertificate.Id}/download"
                };
            }

            var certificateNumber = await GenerateCertificateNumberAsync();

            var certificate = new Certificate
            {
                UserId = generateCertificateDto.UserId,
                CourseId = generateCertificateDto.CourseId,
                CertificateNumber = certificateNumber,
                CourseTitle = generateCertificateDto.CourseTitle,
                UserFullName = generateCertificateDto.UserFullName,
                CompletedAt = generateCertificateDto.CompletedAt,
                IssuedAt = DateTime.UtcNow
            };

            _context.Certificates.Add(certificate);
            await _context.SaveChangesAsync();

            // Generate PDF
            var pdfBytes = await GenerateCertificatePdfAsync(new CertificateDto
            {
                Id = certificate.Id,
                UserId = certificate.UserId,
                CourseId = certificate.CourseId,
                CertificateNumber = certificate.CertificateNumber,
                CourseTitle = certificate.CourseTitle,
                UserFullName = certificate.UserFullName,
                CompletedAt = certificate.CompletedAt,
                IssuedAt = certificate.IssuedAt
            });

            // Save PDF file
            var fileName = $"certificate_{certificate.Id}_{certificateNumber}.pdf";
            var filePath = Path.Combine("wwwroot", "certificates", fileName);
            
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            await File.WriteAllBytesAsync(filePath, pdfBytes);

            certificate.FilePath = filePath;
            await _context.SaveChangesAsync();

            return new CertificateDto
            {
                Id = certificate.Id,
                UserId = certificate.UserId,
                CourseId = certificate.CourseId,
                CertificateNumber = certificate.CertificateNumber,
                CourseTitle = certificate.CourseTitle,
                UserFullName = certificate.UserFullName,
                CompletedAt = certificate.CompletedAt,
                IssuedAt = certificate.IssuedAt,
                FilePath = certificate.FilePath,
                DownloadUrl = $"/api/certificates/{certificate.Id}/download"
            };
        }

        public async Task<byte[]> GenerateCertificatePdfAsync(CertificateDto certificate)
        {
            using var memoryStream = new MemoryStream();
            
            // Create PDF document
            var document = new Document(PageSize.A4, 50, 50, 50, 50);
            var writer = PdfWriter.GetInstance(document, memoryStream);
            
            document.Open();

            // Add certificate content
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24, BaseColor.DARK_GRAY);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 16, BaseColor.BLACK);
            var smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.GRAY);

            // Title
            var title = new Paragraph("CERTIFICATE OF COMPLETION", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 30
            };
            document.Add(title);

            // Certificate text
            var certificateText = new Paragraph("This is to certify that", normalFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(certificateText);

            // User name
            var userName = new Paragraph(certificate.UserFullName, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20, BaseColor.DARK_GRAY))
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(userName);

            // Course completion text
            var completionText = new Paragraph($"has successfully completed the course", normalFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(completionText);

            // Course title
            var courseTitle = new Paragraph($"\"{certificate.CourseTitle}\"", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.DARK_GRAY))
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 30
            };
            document.Add(courseTitle);

            // Completion date
            var completionDate = new Paragraph($"Completed on: {certificate.CompletedAt:MMMM dd, yyyy}", smallFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(completionDate);

            // Issued date
            var issuedDate = new Paragraph($"Certificate issued on: {certificate.IssuedAt:MMMM dd, yyyy}", smallFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 30
            };
            document.Add(issuedDate);

            // Certificate number
            var certNumber = new Paragraph($"Certificate Number: {certificate.CertificateNumber}", smallFont)
            {
                Alignment = Element.ALIGN_CENTER
            };
            document.Add(certNumber);

            document.Close();
            writer.Close();

            return memoryStream.ToArray();
        }

        public async Task<bool> DeleteCertificateAsync(int id)
        {
            var certificate = await _context.Certificates.FindAsync(id);
            if (certificate == null)
            {
                return false;
            }

            // Delete PDF file if it exists
            if (!string.IsNullOrEmpty(certificate.FilePath) && File.Exists(certificate.FilePath))
            {
                File.Delete(certificate.FilePath);
            }

            _context.Certificates.Remove(certificate);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string> GenerateCertificateNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var month = DateTime.UtcNow.Month;
            var day = DateTime.UtcNow.Day;
            
            var count = await _context.Certificates
                .Where(c => c.IssuedAt.Date == DateTime.UtcNow.Date)
                .CountAsync();

            var certificateNumber = $"CERT-{year}{month:D2}{day:D2}-{(count + 1):D4}";
            
            return certificateNumber;
        }
    }
}
