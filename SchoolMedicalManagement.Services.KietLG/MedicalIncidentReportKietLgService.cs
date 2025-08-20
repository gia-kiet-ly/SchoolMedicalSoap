using SchoolMedicalManagement.Repositories.KietLG;
using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Services.KietLG
{
    public class MedicalIncidentReportKietLgService : IMedicalIncidentReportKietLgService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MedicalIncidentReportKietLgService() =>

            _unitOfWork ??= new UnitOfWork();


        public async Task<int> CreateAsync(MedicalIncidentReportKietLg medical)
        {
            return await _unitOfWork.MedicalIncidentReportKietLgRepository.CreateAsync(medical);
        }

        public Task<List<MedicalIncidentReportKietLg>> GetAllAsync()
        {
            return _unitOfWork.MedicalIncidentReportKietLgRepository.GetAllAsync();
        }

        public Task<MedicalIncidentReportKietLg> GetByIdAsync(int id)
        {
            return _unitOfWork.MedicalIncidentReportKietLgRepository.GetByIdAsync(id);
        }

        public Task<bool> RemoveAsync(int id)
        {
            var medical = _unitOfWork.MedicalIncidentReportKietLgRepository.GetById(id);
            return _unitOfWork.MedicalIncidentReportKietLgRepository.RemoveAsync(medical);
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
            return await _unitOfWork.MedicalIncidentReportKietLgRepository.SearchAsync(
                id, severityLevel, studentName, doctorInCharge, incidentDate, isHospitalized, reportedBy, incidentTypeId
            );
        }

        public async Task<int> UpdateAsync(MedicalIncidentReportKietLg medical)
        {
            return await _unitOfWork.MedicalIncidentReportKietLgRepository.UpdateAsync(medical);
        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> GetAllWithPagingAsync(int currentPage, int pageSize)
        {
            return await _unitOfWork.MedicalIncidentReportKietLgRepository.GetAllWithPagingAsync(currentPage, pageSize);
        }

        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(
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
            return await _unitOfWork.MedicalIncidentReportKietLgRepository.SearchWithPagingAsync(
                id, severityLevel, studentName, doctorInCharge, incidentDate, isHospitalized, reportedBy, incidentTypeId,
                currentPage, pageSize
            );
        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(SearchMedicalIncidentReportKietLgRequest searchRequest)
        {
            var result = await _unitOfWork.MedicalIncidentReportKietLgRepository.SearchWithPagingAsync(searchRequest);
            return result ?? new PaginationResult<List<MedicalIncidentReportKietLg>>();
        }
    }
}
