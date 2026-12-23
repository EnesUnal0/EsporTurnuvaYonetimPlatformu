using Espor_Turnuva_Yönetim_Platformu.Data;

namespace Espor_Turnuva_Yönetim_Platformu.Repositories.Implementations
{
    // Tek bir sınıf bütün entity'lere hizmet eder (Generic Repository).
    // DbContext istek başına bir tane oluşturulduğu için aynı istekteki
    // bütün repository'ler aynı DbContext'i paylaşır.
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;

        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<T> Query()
        {
            return _context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
