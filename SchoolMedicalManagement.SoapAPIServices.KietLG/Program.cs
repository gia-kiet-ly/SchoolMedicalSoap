using SchoolMedicalManagement.Services.KietLG;
using SchoolMedicalManagement.SoapAPIServices.KietLG.SoapServices;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IServiceProviders, ServiceProviders>();
builder.Services.AddScoped<IMedicalIncidentReportKietLgSoapService, MedicalIncidentReportKietLgSoapService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSoapEndpoint<IMedicalIncidentReportKietLgSoapService>("/MedicalIncidentReportKietLgSoapService.asmx", new SoapEncoderOptions());

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
