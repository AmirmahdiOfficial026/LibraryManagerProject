using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Application.Service;
using AllameDehkhoda.Infrastructure.Extentions;

namespace AllameDehkhoda.Web.Extention
{
    public static class HostExtention
    {
        public static WebApplication ConfigureService(this WebApplicationBuilder builder)
        {
            builder.Services.AddInfrastructureDependencyInjection();
            builder.Services.AddScoped<IBookService, BookService>();
            builder.Services.AddScoped<IBorrowService, BorrowService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            return builder.Build();
        }
    }
}
