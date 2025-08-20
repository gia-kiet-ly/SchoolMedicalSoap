using Microsoft.EntityFrameworkCore;
using SchoolMedicalManagement.Repositories.KietLG.Basic;
using SchoolMedicalManagement.Repositories.KietLG.DBContext;
using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Repositories.KietLG
{
    public class MedicalIncidentReportKietLgRepository : GenericRepository<MedicalIncidentReportKietLg>
    {
        public MedicalIncidentReportKietLgRepository() =>

            _context ??= new SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext();

        public MedicalIncidentReportKietLgRepository(SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext context) =>
        _context = context;

        public async Task<List<MedicalIncidentReportKietLg>> GetAllAsync()
        {
            var medical = await _context.MedicalIncidentReportKietLgs
                 .Include(v => v.IncidentTypeKietLg)
                 .ToListAsync();
            return medical ?? new List<MedicalIncidentReportKietLg>();
        }
        public async Task<MedicalIncidentReportKietLg> GetByIdAsync(int id)
        {
            var medical = await _context.MedicalIncidentReportKietLgs
                .Include(v => v.IncidentTypeKietLg)
                .FirstOrDefaultAsync(v => v.MedicalIncidentReportKietLgid == id);
            return medical ?? new MedicalIncidentReportKietLg();
        }
        public async Task<List<MedicalIncidentReportKietLg>> SearchAsync(
                int? id,
                int? severityLevel,
                string studentName,
                string doctorInCharge,
                DateTime? incidentDate,
                bool? isHospitalized,
                string reportedBy,
                int? incidentTypeId)
        {
            var incidentReports = await _context.MedicalIncidentReportKietLgs
                .Include(r => r.IncidentTypeKietLg)
                .Where(r => (!id.HasValue || r.MedicalIncidentReportKietLgid == id.Value) &&
                            (!severityLevel.HasValue || r.SeverityLevel == severityLevel.Value) &&
                            (string.IsNullOrEmpty(studentName) || r.StudentName.Contains(studentName)) &&
                            (string.IsNullOrEmpty(doctorInCharge) || r.DoctorInCharge.Contains(doctorInCharge)) &&
                            (!incidentDate.HasValue || r.IncidentDate == incidentDate.Value) &&
                            (!isHospitalized.HasValue || r.IsHospitalized == isHospitalized.Value) &&
                            (string.IsNullOrEmpty(reportedBy) || r.ReportedBy.Contains(reportedBy)) &&
                            (!incidentTypeId.HasValue || r.IncidentTypeKietLgid == incidentTypeId.Value))
                .ToListAsync();

            return incidentReports ?? new List<MedicalIncidentReportKietLg>();
        }

        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> GetAllWithPagingAsync(int currentPage, int pageSize)
        {
            var medical = await this.GetAllAsync();
            var totalItems = medical.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            medical = medical
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var paginationResult = new PaginationResult<List<MedicalIncidentReportKietLg>>
            {
                Items = medical,
                TotalItems = totalItems,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalPages = totalPages
            };
            return paginationResult;

        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchWithPagingAsync(
                int? id,
                int? severityLevel,
                string studentName,
                string doctorInCharge,
                DateTime? incidentDate,
                bool? isHospitalized,
                string reportedBy,
                int? incidentTypeId,
                int currentPage,
                int pageSize)
        {
            var medical = await this.SearchAsync(
                id,
                severityLevel,
                studentName,
                doctorInCharge,
                incidentDate,
                isHospitalized,
                reportedBy,
                incidentTypeId
            );
            var totalItems = medical.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            medical = medical
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var paginationResult = new PaginationResult<List<MedicalIncidentReportKietLg>>
            {
                Items = medical,
                TotalItems = totalItems,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalPages = totalPages
            };
            return paginationResult;

        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchWithPagingAsync(SearchMedicalIncidentReportKietLgRequest searchRequest)
        {
            var medicalReports = await this.SearchAsync(
                searchRequest.Id,
                searchRequest.SeverityLevel,
                searchRequest.StudentName,
                searchRequest.DoctorInCharge,
                searchRequest.IncidentDate,
                searchRequest.IsHospitalized,
                searchRequest.ReportedBy,
                searchRequest.IncidentTypeId
            );

            var totalItems = medicalReports.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / searchRequest.PageSize.GetValueOrDefault());

            medicalReports = medicalReports
                .Skip((searchRequest.CurrentPage.GetValueOrDefault() - 1) * searchRequest.PageSize.GetValueOrDefault())
                .Take(searchRequest.PageSize.GetValueOrDefault())
                .ToList();

            var paginationResult = new PaginationResult<List<MedicalIncidentReportKietLg>>
            {
                Items = medicalReports,
                TotalItems = totalItems,
                CurrentPage = searchRequest.CurrentPage.GetValueOrDefault(),
                PageSize = searchRequest.PageSize.GetValueOrDefault(),
                TotalPages = totalPages
            };

            return paginationResult;
        }

    }
}
