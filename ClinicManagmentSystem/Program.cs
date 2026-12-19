using ClinicManagementSystem;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories;
using ClinicManagmentSystem.Context;
using ClinicManagmentSystem.Repo.Classes;
using ClinicManagmentSystem.Repo.InterFace;
using ClinicManagmentSystem.Services.Classes;
using ClinicManagmentSystem.Services.InterFace;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile(new MappingProfile());
});
builder.Services.AddDbContext<ClinicDbContext>(confing =>
{
    confing.UseSqlServer(

        builder.Configuration.GetConnectionString("DefaultConnection")
        );
}
);

var app = builder.Build();
await app.MigrateAndSeedAsync();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
