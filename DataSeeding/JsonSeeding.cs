using Clinecal_Managment.Contexts;
using Clinecal_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinecal_Managment.DataSeeding
{
    public static class JsonSeeding
    {
        public static async Task SeedingData<T>(string fileName,string folderName,ILogger logger, ClinicDbContext _context ,CancellationToken ct) where T : BaseEntity
        {
            try
            {
                var data = LoadFromJson<T>(fileName, folderName);
                if(!await _context.Set<T>().AnyAsync(ct)) 
                {
                    if (data is null)
                        throw new Exception($"No Data To Add {fileName}");
                    await _context.AddRangeAsync(data, ct);
                }
                if( _context.ChangeTracker.HasChanges())
                   await _context.SaveChangesAsync(ct); 



            }
            catch (Exception)
            {

                throw;
            }

        }

        private static  List<T> LoadFromJson<T>(string fileName ,string folderName) 
        {
            //Compine the path 
            var path = Path.Combine(folderName, fileName);
            if(!File.Exists(path))
                throw new FileNotFoundException($"Can not find this file -{fileName}");
            //Add Json Desirilization options
            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            //Read the Data and Desirialize it 
            var data = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path),options);
            return data ?? [];
        }



    }
}
