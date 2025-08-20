using SchoolMedicalManagement.Repositories.KietLG;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Services.KietLG
{
    public class IncidentTypeKietLgService
    {
        private readonly IUnitOfWork _unitOfWork;

        public IncidentTypeKietLgService() =>

         _unitOfWork ??= new UnitOfWork();
        public async Task<List<IncidentTypeKietLg>> GetAllAsync()
        {
            return await _unitOfWork.IncidentTypeKietLgRepository.GetAllAsync();
        }
        public async Task<IncidentTypeKietLg?> GetByIdAsync(int id)
        {
            return await _unitOfWork.IncidentTypeKietLgRepository.GetByIdAsync(id);
        }
        public async Task<int> CreateAsync(IncidentTypeKietLg entity)
        {
            return await _unitOfWork.IncidentTypeKietLgRepository.CreateAsync(entity);
        }
        public async Task<int> UpdateAsync(IncidentTypeKietLg entity)
        {
            return await _unitOfWork.IncidentTypeKietLgRepository.UpdateAsync(entity);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.IncidentTypeKietLgRepository.GetByIdAsync(id);
            if (entity == null) return false;
            return await _unitOfWork.IncidentTypeKietLgRepository.RemoveAsync(entity);
        }
    }
}
