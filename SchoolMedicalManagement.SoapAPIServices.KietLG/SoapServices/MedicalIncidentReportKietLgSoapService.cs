using SchoolMedicalManagement.SoapAPIServices.KietLG.SoapModels;
using System.ServiceModel;
using System.Text.Json.Serialization;
using System.Text.Json;
using SchoolMedicalManagement.Services.KietLG;

namespace SchoolMedicalManagement.SoapAPIServices.KietLG.SoapServices
{
    [ServiceContract]
    public interface IMedicalIncidentReportKietLgSoapService
    {
        [OperationContract]
        Task<List<MedicalIncidentReportKietLg>> GetMedicalIncidentReportKietLgsAsync();

        [OperationContract]
        Task<MedicalIncidentReportKietLg> GetMedicalIncidentReportKietLgAsync(int id);

        [OperationContract]
        Task<int> CreateMedicalIncidentReportKietLgAsync(MedicalIncidentReportKietLg medical);

        [OperationContract]
        Task<int> UpdateMedicalIncidentReportKietLgAsync(MedicalIncidentReportKietLg medical);

        [OperationContract]
        Task<int> DeleteMedicalIncidentReportKietLgAsync(int id);
    }
    public class MedicalIncidentReportKietLgSoapService : IMedicalIncidentReportKietLgSoapService
    {
        private readonly IServiceProviders _serviceProviders;

        public MedicalIncidentReportKietLgSoapService(IServiceProviders serviceProvider) => _serviceProviders = serviceProvider;

        public async Task<int> CreateMedicalIncidentReportKietLgAsync(MedicalIncidentReportKietLg medical)
        {
            try
            {

                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };


                var medicalJsonString = JsonSerializer.Serialize(medical, opt);


                var medicalRMO = JsonSerializer.Deserialize<SchoolMedicalManagement.Repositories.KietLG.Models.MedicalIncidentReportKietLg>(medicalJsonString, opt);

                var result = await _serviceProviders.MedicalIncidentReportKietLgService.CreateAsync(medicalRMO);

                return result;
            }
            catch (Exception ex) { }

            return 0;
        }

        public async Task<int> DeleteMedicalIncidentReportKietLgAsync(int id)
        {
            try
            {
                var result = await _serviceProviders.MedicalIncidentReportKietLgService.RemoveAsync(id);

                return result ? 1 : 0;
            }
            catch (Exception ex) { }

            return 0;
        }

        public async Task<List<MedicalIncidentReportKietLg>> GetMedicalIncidentReportKietLgsAsync()
        {
            try
            {
                var medical = await _serviceProviders.MedicalIncidentReportKietLgService.GetAllAsync();


                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };


                var medicalJsonString = JsonSerializer.Serialize(medical, opt);


                var result = JsonSerializer.Deserialize<List<MedicalIncidentReportKietLg>>(medicalJsonString, opt);

                return result;
            }
            catch (Exception ex) { }

            return new List<MedicalIncidentReportKietLg>();
        }

        public async Task<MedicalIncidentReportKietLg> GetMedicalIncidentReportKietLgAsync(int id)
        {
            try
            {
                var medicalRMO = await _serviceProviders.MedicalIncidentReportKietLgService.GetByIdAsync(id);


                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };


                var medicalJsonString = JsonSerializer.Serialize(medicalRMO, opt);


                var result = JsonSerializer.Deserialize<MedicalIncidentReportKietLg>(medicalJsonString, opt);

                return result;
            }
            catch (Exception ex) { }

            return new MedicalIncidentReportKietLg();
        }

        public async Task<int> UpdateMedicalIncidentReportKietLgAsync(MedicalIncidentReportKietLg medical)
        {
            try
            {

                var opt = new JsonSerializerOptions() { ReferenceHandler = ReferenceHandler.IgnoreCycles, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

                var medicalJsonString = JsonSerializer.Serialize(medical, opt);

                var cashDepositSlipRMO = JsonSerializer.Deserialize<SchoolMedicalManagement.Repositories.KietLG.Models.MedicalIncidentReportKietLg>(medicalJsonString, opt);

                var result = await _serviceProviders.MedicalIncidentReportKietLgService.UpdateAsync(cashDepositSlipRMO);

                return result;
            }
            catch (Exception ex) { }

            return 0;

        }
    }
}
