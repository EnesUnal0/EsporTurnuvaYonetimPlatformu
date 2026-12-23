using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    // Identity'nin İngilizce hata mesajlarını Türkçeleştirir.
    public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        {
            return Create(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalıdır.");
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return Create(nameof(PasswordRequiresNonAlphanumeric), "Şifre en az bir özel karakter içermelidir (örneğin ! veya ?).");
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return Create(nameof(PasswordRequiresDigit), "Şifre en az bir rakam içermelidir.");
        }

        public override IdentityError PasswordRequiresLower()
        {
            return Create(nameof(PasswordRequiresLower), "Şifre en az bir küçük harf içermelidir.");
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return Create(nameof(PasswordRequiresUpper), "Şifre en az bir büyük harf içermelidir.");
        }

        public override IdentityError DuplicateEmail(string email)
        {
            return Create(nameof(DuplicateEmail), "Bu e-posta adresiyle kayıtlı bir hesap var.");
        }

        public override IdentityError DuplicateUserName(string userName)
        {
            return Create(nameof(DuplicateUserName), "Bu kullanıcı adı kullanılıyor.");
        }

        public override IdentityError InvalidUserName(string? userName)
        {
            return Create(nameof(InvalidUserName), "E-posta adresinde Türkçe karakter veya boşluk kullanmayın.");
        }

        private static IdentityError Create(string code, string description)
        {
            return new IdentityError { Code = code, Description = description };
        }
    }
}
