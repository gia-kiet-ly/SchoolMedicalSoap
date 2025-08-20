using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Services.KietLG
{
    public interface IServiceProviders
    {
        SystemUserAccountService UserAccountService { get; }
        IMedicalIncidentReportKietLgService MedicalIncidentReportKietLgService { get; }
        IncidentTypeKietLgService IncidentTypeKietLgService { get; }
    }
    public class ServiceProviders : IServiceProviders
    {
        private SystemUserAccountService _systemUserAccountService;
        private IMedicalIncidentReportKietLgService _medicalIncidentReportKietLgService;
        private IncidentTypeKietLgService _incidentTypeKietLgService;

        public ServiceProviders() { }

        public SystemUserAccountService UserAccountService
        {
            get { return _systemUserAccountService ??= new SystemUserAccountService(); }
        }

        public IMedicalIncidentReportKietLgService MedicalIncidentReportKietLgService
        {
            get { return _medicalIncidentReportKietLgService ??= new MedicalIncidentReportKietLgService(); }
        }

        public IncidentTypeKietLgService IncidentTypeKietLgService
        {
            get { return _incidentTypeKietLgService ??= new IncidentTypeKietLgService(); }
        }
    }
}
