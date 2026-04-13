using Microsoft.EntityFrameworkCore;

namespace BlazorAppFinalProject.Data
{
    public static class Extentoins
    {
        public static void AddDatabase(this IServiceCollection services)
        {
            services.AddDbContext<ProjectContext>(o =>
            {
                o.UseSqlServer("Server=.\\SQLEXPRESS;Database=BlazorDatabase;" +
                    "MultipleActiveResultSets=true;Integrated Security=True;" +
                    "TrustServerCertificate=True;");
            });
        }
    }
}
