using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AllameDehkhoda.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionBuilder.UseSqlServer("Server=.;Initial Catalog=AllameDehKhodaDB;" +
                "Integrated Security=True;Trust Server Certificate=True");
            return new AppDbContext(optionBuilder.Options);
        }
    }
}
