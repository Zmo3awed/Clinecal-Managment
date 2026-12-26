using Clinecal_Managment.DataSeeding;
using Clinecal_Managment.Contexts;
using Clinecal_Managment.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinecal_Managment.Extinsions
{
    public static class ProgramExtinsion
    {
        public static async Task SeedingDataWithPendingMigrations(this WebApplication app,CancellationToken ct = default)
            
        {
            //Make The Scope (UnManagedResource)
           using var scope = app.Services.CreateScope();
            //Get the Services From DI Container 
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var pending = await context.Database.GetPendingMigrationsAsync(ct);
            if (pending.Any())
            {
                 await context.Database.MigrateAsync(ct);
            }

            var path = Path.Combine(app.Environment.ContentRootPath, "DataSeeding","Files");
            await JsonSeeding.SeedingData<Clinic>("clinics.json", path, logger, context, ct);
            await JsonSeeding.SeedingData<Doctor>("doctors.json", path, logger, context, ct);
            await JsonSeeding.SeedingData<Patient>("patients.json", path, logger, context, ct);


        }


    }
}
