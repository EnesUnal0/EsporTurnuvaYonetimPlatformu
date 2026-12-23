namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class FileService : IFileService
    {
        private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB

        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment _environment;

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> ValidateImageAsync(IFormFile file)
        {
            if (file.Length == 0)
                return "Seçilen dosya boş.";

            if (file.Length > MaxFileSize)
                return "Görsel en fazla 2 MB olabilir.";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                return "Yalnızca JPG, PNG veya WEBP yükleyebilirsiniz.";

            // Uzantı değiştirilerek yüklenen zararlı dosyaları engellemek için
            // dosyanın ilk baytlarına (imzasına) da bakıyoruz.
            var header = new byte[12];

            await using var stream = file.OpenReadStream();
            await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);

            bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

            bool isPng = header[0] == 0x89 && header[1] == 0x50
                && header[2] == 0x4E && header[3] == 0x47;

            bool isWebp = header[0] == 'R' && header[1] == 'I'
                && header[2] == 'F' && header[3] == 'F'
                && header[8] == 'W' && header[9] == 'E'
                && header[10] == 'B' && header[11] == 'P';

            return isJpeg || isPng || isWebp
                ? null
                : "Dosya geçerli bir görsel değil.";
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            // Kullanıcının dosya adını kullanmıyoruz, rastgele ad veriyoruz.
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{extension}";

            var directory = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(directory);

            await using var stream = new FileStream(
                Path.Combine(directory, fileName), FileMode.CreateNew);
            await file.CopyToAsync(stream);

            return $"/uploads/{folder}/{fileName}";
        }

        public void DeleteImage(string? url)
        {
            // Yalnızca bizim yüklediğimiz dosyaları sil
            if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/"))
                return;

            var path = Path.Combine(
                _environment.WebRootPath,
                url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
