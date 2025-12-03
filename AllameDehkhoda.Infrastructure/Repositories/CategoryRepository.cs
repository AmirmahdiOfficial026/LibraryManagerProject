
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;
using AllameDehkhoda.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AllameDehkhoda.Infrastructure.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        public CategoryRepository(IDbContextFactory<AppDbContext> contextFactory) : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }
    }
}
