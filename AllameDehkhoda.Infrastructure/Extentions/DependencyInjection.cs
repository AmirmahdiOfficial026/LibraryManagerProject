
using AllameDehkhoda.Domain.Interfacies;
using AllameDehkhoda.Infrastructure.Data;
using AllameDehkhoda.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AllameDehkhoda.Infrastructure.Extentions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDependencyInjection(this IServiceCollection services)
        {
            services.AddDbContextFactory<AppDbContext>();
            services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>))
                .AddScoped<IBookRepository, BookRepository>().AddScoped<IMemberRepository, MemberRepository>()
                .AddScoped<IBorrowRepository, BorrowRepository>().AddScoped<ICategoryRepository, CategoryRepository>();
            return services;
        }
    }
}
