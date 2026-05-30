using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s32529.Data;
using PJATK_APBD_Cw8_s32529.Services;
 
var builder = WebApplication.CreateBuilder(args);

//    appsettings.json -> appsettings.{Environment}.json
//    -> User Secrets
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException(
                           "Brak connection stringa 'DefaultConnection'. Dodaj go w appsettings.json lub User Secrets.");

 builder.Services.AddDbContext<HospitalContext>(options =>
     options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPatientService, PatientService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();
 
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                       // /openapi/v1.json
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "PJATK_APBD_Cw8_s32529 v1"));
}
 
app.UseHttpsRedirection();
 
app.MapControllers();
 
app.Run();