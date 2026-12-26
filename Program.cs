
using Clinecal_Managment.Contexts;
using Clinecal_Managment.Exceptions;
using Clinecal_Managment.Extinsions;
using Clinecal_Managment.Profiles;
using Clinecal_Managment.Repositry.Class;
using Clinecal_Managment.Repositry.Interface;
using Clinecal_Managment.Service.Class;
using Clinecal_Managment.Service.Interface;
using Clinecal_Managment.Services.Classes;
using Clinecal_Managment.Services.Interfaces;
using Clinecal_Managment.Validator.DoctorValidators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Threading.Tasks;

namespace Clinecal_Managment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ClinicDbContext>(o=>o
            .UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
                ));
            builder.Services.AddAutoMapper(config => config.AddProfile(new MappingProfile()));


            #region MyServices
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped(typeof(IGenaricRepositry<>), typeof(GenaricRrepositry<>));
            builder.Services.AddScoped<IDoctorRepositry, DoctorRepositry>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IAppoitmentRepositary,AppoitmentRepositary>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            #endregion

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateDoctorDtoValidation>();
            builder.Services.AddProblemDetails();
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();




            var app = builder.Build();

            await app.SeedingDataWithPendingMigrations();
            app.UseExceptionHandler();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(); 
                                
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
