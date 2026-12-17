using ClinicManagmentSystem.Context;
using ClinicManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagmentSystem.DataSeeding
{
    public class ClinicDataSeeder
    {

        public static async Task SeedAsync(ClinicDbContext dbContext, string folderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Clinics.AnyAsync(ct))
                {
                    var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                    dbContext.Clinics.AddRange(clinics);

                    if (dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync(ct);
                        logger.LogInformation($"Seeded {clinics.Count} Clinic");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
        }




        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Seed file not found: {fullPath}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
        }

    }
}
