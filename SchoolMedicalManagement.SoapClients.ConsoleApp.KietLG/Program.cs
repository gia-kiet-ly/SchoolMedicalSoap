// See https://aka.ms/new-console-template for more information
using WCFService;

Console.WriteLine("Hello, World!");

// Declare Soap Service Client
IMedicalIncidentReportKietLgSoapService medical = new MedicalIncidentReportKietLgSoapServiceClient
    (MedicalIncidentReportKietLgSoapServiceClient.EndpointConfiguration.BasicHttpBinding_IMedicalIncidentReportKietLgSoapService);

Console.ForegroundColor = ConsoleColor.Green;
Console.Clear();
Console.WriteLine("========================================");
Console.WriteLine("1. Get All Medical Incident Reports");
Console.WriteLine("========================================");
var medicals = await medical.GetMedicalIncidentReportKietLgsAsync();
var medicalsJsonString = System.Text.Json.JsonSerializer.Serialize(
    medicals, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(medicalsJsonString);
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine("2. Get Medical Incident Report By Id (Id = 2)");
Console.WriteLine("========================================");
var medicalgetid = await medical.GetMedicalIncidentReportKietLgAsync(2);
var medicalJsonStringById = System.Text.Json.JsonSerializer.Serialize(
    medicalgetid, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(medicalJsonStringById);
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine("3. Create New Medical Incident Report");
Console.WriteLine("========================================");
var newMedical = new MedicalIncidentReportKietLg
{
    IncidentDate = DateTime.Now,
    StudentName = "Vu153",
    SeverityLevel = 3,
    Description = "Trượt ngã trong sân trường",
    DoctorInCharge = "Dr. Kiet",
    IsHospitalized = false,
    ReportedBy = "Teacher Binh",
    CreatedDate = DateTime.Now,
    IncidentTypeKietLgid = 1
};
var createResult = await medical.CreateMedicalIncidentReportKietLgAsync(newMedical);
Console.WriteLine($"Create Result: {(createResult > 0 ? "Success" : "Failed")} (Result Code: {createResult})");
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine("4. Update Medical Incident Report (Id = 2)");
Console.WriteLine("========================================");
var updateMedical = new MedicalIncidentReportKietLg
{
    MedicalIncidentReportKietLgid = 37,
    IncidentDate = DateTime.Now,
    StudentName = "Vu155",
    SeverityLevel = 4,
    Description = "Cập nhật: va chạm khi chơi thể thao",
    DoctorInCharge = "Dr. Kiet Updated",
    IsHospitalized = true,
    ReportedBy = "Teacher Binh",
    CreatedDate = DateTime.Now,
    IncidentTypeKietLgid = 2
};
var updateResult = await medical.UpdateMedicalIncidentReportKietLgAsync(updateMedical);
Console.WriteLine($"Update Result: {(updateResult > 0 ? "Success" : "Failed")} (Result Code: {updateResult})");
Console.WriteLine();

Console.WriteLine("========================================");
Console.WriteLine("5. Delete Medical Incident Report (Id = 37)");
Console.WriteLine("========================================");
var deleteResult = await medical.DeleteMedicalIncidentReportKietLgAsync(37);
var deleteResultMessage = deleteResult > 0 ? "Delete successful" : "Delete failed";
Console.WriteLine($"Delete Result: {deleteResultMessage} (Result Code: {deleteResult})");
Console.WriteLine("========================================");
