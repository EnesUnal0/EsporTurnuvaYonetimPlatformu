namespace Espor_Turnuva_Yönetim_Platformu.Repositories.Interfaces
{
    // Bütün tablolar için ortak veri erişim sözleşmesi.
    // T yerine Game, Team, Tournament gibi bir entity gelir.
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task<T?> GetByIdAsync(int id);

        Task AddAsync(T entity);

        void Remove(T entity);

        Task SaveChangesAsync();
    }
}
