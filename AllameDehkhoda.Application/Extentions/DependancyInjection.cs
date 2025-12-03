using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace AllameDehkhoda.Application.Extentions
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddApplicationDependancyInjection(this IServiceCollection services)
        {
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<IBorrowService, BorrowService>();
            return services;
        }
    }
}
