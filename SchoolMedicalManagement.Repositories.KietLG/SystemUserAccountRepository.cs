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
    public class SystemUserAccountRepository : GenericRepository<SystemUserAccount>
    {
        public SystemUserAccountRepository()
        {
            _context ??= new SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext();
        }
        public SystemUserAccountRepository(SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext context)
        {
            _context = context;
        }
        public async Task<SystemUserAccount?> GetUserAccountAsync(string userName, string password)
        {
            {
                return await _context.SystemUserAccounts
                    .FirstOrDefaultAsync(u =>
                        u.UserName == userName &&
                        u.Password == password &&
                        u.IsActive == true);
            }
        }
    }
}
