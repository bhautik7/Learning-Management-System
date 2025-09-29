using LMS.API.DTOs;

namespace LMS.API.Services
{
    public interface ICertificateService
    {
        Task<List<CertificateDto>> GetUserCertificatesAsync(int userId);
        Task<CertificateDto?> GetCertificateByIdAsync(int id);
        Task<CertificateDto> GenerateCertificateAsync(GenerateCertificateDto generateCertificateDto);
        Task<byte[]> GenerateCertificatePdfAsync(CertificateDto certificate);
        Task<bool> DeleteCertificateAsync(int id);
        Task<string> GenerateCertificateNumberAsync();
    }
}
