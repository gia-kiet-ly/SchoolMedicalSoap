using SchoolMedicalManagement.Repositories.KietLG.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Repositories.KietLG
{
    public interface IUnitOfWork : IDisposable
    {
        SystemUserAccountRepository SystemUserAccountRepository { get; }
        MedicalIncidentReportKietLgRepository MedicalIncidentReportKietLgRepository { get; }
        IncidentTypeKietLgRepository IncidentTypeKietLgRepository { get; }
        int SaveChangesWithTransaction();
        Task<int> SaveChangesWithTransactionAsync();
    }
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext _context;
        private SystemUserAccountRepository _systemUserAccountRepository;
        private MedicalIncidentReportKietLgRepository _medicalIncidentReportKietLgRepository;
        private IncidentTypeKietLgRepository _incidentTypeKietLgRepository;


        public UnitOfWork() => _context ??= new SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext();

        public SystemUserAccountRepository SystemUserAccountRepository
        {
            get { return _systemUserAccountRepository ??= new SystemUserAccountRepository(_context); }
        }
        public MedicalIncidentReportKietLgRepository MedicalIncidentReportKietLgRepository
        {
            get { return _medicalIncidentReportKietLgRepository ??= new MedicalIncidentReportKietLgRepository(_context); }
        }
        public IncidentTypeKietLgRepository IncidentTypeKietLgRepository
        {
            get { return _incidentTypeKietLgRepository ??= new IncidentTypeKietLgRepository(_context); }
        }
        public void Dispose()
        {
            _context?.Dispose();
        }


        public int SaveChangesWithTransaction()
        {
            int result = -1;


            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = _context.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {

                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }

        public async Task<int> SaveChangesWithTransactionAsync()
        {
            int result = -1;


            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = await _context.SaveChangesAsync();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {

                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }
    }
}
