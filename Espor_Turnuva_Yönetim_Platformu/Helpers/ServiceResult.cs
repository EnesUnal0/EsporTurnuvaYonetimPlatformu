namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    // Service metotlarının Controller'a "oldu / olmadı, sebebi şu" demesini sağlar.
    public class ServiceResult
    {
        public bool Success { get; private set; }

        public string Message { get; private set; } = string.Empty;

        // Yeni kayıt eklendiğinde oluşan Id
        public int Id { get; private set; }

        public static ServiceResult Ok(string message, int id = 0)
        {
            return new ServiceResult { Success = true, Message = message, Id = id };
        }

        public static ServiceResult Fail(string message)
        {
            return new ServiceResult { Success = false, Message = message };
        }
    }
}
