namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    // Sayfalanmış listelerin ortak taşıyıcısı
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();

        public int Page { get; set; } = 1;

        public int TotalPages { get; set; } = 1;

        public int TotalCount { get; set; }
    }
}
