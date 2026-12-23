namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    // jQuery DataTables'ın sunucuya gönderdiği bilgiler (bkz. wwwroot/admin/js/admin.js)
    public class DataTableRequest
    {
        public int Draw { get; set; }

        public int Start { get; set; }

        public int Length { get; set; } = 10;

        public string? Search { get; set; }

        public string? OrderColumn { get; set; }

        public string? OrderDir { get; set; }

        public bool Descending => OrderDir == "desc";

        // Manipüle edilmiş değerlere karşı sınırla
        public int Skip => Math.Max(0, Start);

        public int Take => Length < 1 || Length > 100 ? 10 : Length;
    }

    // DataTables'ın beklediği JSON cevabı
    public class DataTableResponse
    {
        public int Draw { get; set; }

        // Filtreden önceki toplam kayıt
        public int RecordsTotal { get; set; }

        // Arama/filtre sonrasındaki toplam kayıt
        public int RecordsFiltered { get; set; }

        // Yalnızca istenen sayfanın kayıtları
        public IEnumerable<object> Data { get; set; } = new List<object>();
    }
}
