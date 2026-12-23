namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    // Site yurt dışındaki bir sunucuda yayınlansa bile saatler doğru görünsün.
    // Türkiye yıl boyunca UTC+3 kullanır.
    public static class TurkeyTime
    {
        public static DateTime Now => DateTime.UtcNow.AddHours(3);

        public static DateTime FromUtc(DateTime utcDate)
        {
            return utcDate.AddHours(3);
        }
    }
}
