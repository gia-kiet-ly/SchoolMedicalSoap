using Microsoft.EntityFrameworkCore;
using SchoolMedicalManagement.Repositories.KietLG.Basic;
using SchoolMedicalManagement.Repositories.KietLG.DBContext;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Repositories.KietLG
{
    public class IncidentTypeKietLgRepository : GenericRepository<IncidentTypeKietLg>
    {
        public IncidentTypeKietLgRepository()
        {
            _context ??= new SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext();
        }
        public IncidentTypeKietLgRepository(SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext context)
        {
            _context = context;
        }
    }
}
