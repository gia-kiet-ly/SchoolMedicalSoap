using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;

namespace SchoolMedicalManagement.Services.KietLG
{
    public interface IMedicalIncidentReportKietLgService
    {
        Task<int> CreateAsync(MedicalIncidentReportKietLg medical);
        Task<List<MedicalIncidentReportKietLg>> GetAllAsync();
        Task<PaginationResult<List<MedicalIncidentReportKietLg>>> GetAllWithPagingAsync(int currentPage, int pageSize);
        Task<MedicalIncidentReportKietLg> GetByIdAsync(int id);
        Task<bool> RemoveAsync(int id);
        Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(int? id, int? severityLevel, string studentName, string doctorInCharge, DateTime? incidentDate, bool? isHospitalized, string reportedBy, int? incidentTypeId, int currentPage, int pageSize);
        Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(SearchMedicalIncidentReportKietLgRequest searchRequest);
        Task<List<MedicalIncidentReportKietLg>> SearchAsync(int? id, int? severityLevel, string studentName, string doctorInCharge, DateTime? incidentDate, bool? isHospitalized, string reportedBy, int? incidentTypeId);
        Task<int> UpdateAsync(MedicalIncidentReportKietLg medical);
    }
}