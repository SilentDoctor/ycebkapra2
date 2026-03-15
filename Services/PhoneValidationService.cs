using System.Text.RegularExpressions;
using ArendaApp.Models;

namespace ArendaApp.Services
{
    /// <summary>
    /// Валидация номера мобильного телефона по двум критериям.
    /// Критерий 1: допустимые символы (+, цифры, пробел, дефис, скобки).
    /// Критерий 2: российский формат +7 XXX XXX-XX-XX или 8XXXXXXXXXX.
    /// </summary>
    public class PhoneValidationService
    {
        private static readonly Regex AllowedChars =
            new Regex(@"^[\+\d\s\-\(\)]+$", RegexOptions.Compiled);

        private static readonly Regex RussianPhone =
            new Regex(@"^(\+7|8)[\s\-]?\(?\d{3}\)?[\s\-]?\d{3}[\s\-]?\d{2}[\s\-]?\d{2}$",
                RegexOptions.Compiled);

        public ValidationResult Validate(string phone)
        {
            bool c1 = !string.IsNullOrWhiteSpace(phone) && AllowedChars.IsMatch(phone.Trim());
            bool c2 = !string.IsNullOrWhiteSpace(phone) && RussianPhone.IsMatch(phone.Trim());

            return new ValidationResult
            {
                PhoneNumber           = phone,
                Criterion1Passed      = c1,
                Criterion1Description = "Допустимые символы: +, цифры, пробел, дефис, скобки",
                Criterion2Passed      = c2,
                Criterion2Description = "Российский формат: +7 XXX XXX-XX-XX",
                IsValid               = c1 && c2,
                ResultText            = (c1 && c2) ? "Успешно" : "Не успешно"
            };
        }
    }
}
