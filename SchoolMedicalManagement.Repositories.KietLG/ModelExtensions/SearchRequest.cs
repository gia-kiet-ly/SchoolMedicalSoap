using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Repositories.KietLG.ModelExtensions
{
    public class SearchRequest
    {
        public int? CurrentPage { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
    public class SearchMedicalIncidentReportKietLgRequest : SearchRequest
    {
        public int? Id { get; set; }
        public int? SeverityLevel { get; set; }
        public string? StudentName { get; set; }
        public string? DoctorInCharge { get; set; }
        public DateTime? IncidentDate { get; set; }
        public bool? IsHospitalized { get; set; }
        public string? ReportedBy { get; set; }
        public int? IncidentTypeId { get; set; }

    }
}
