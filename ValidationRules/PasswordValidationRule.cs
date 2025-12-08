using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace WPF_praktikaa7.ValidationRules
{
    public class PasswordValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var password = (value ?? "").ToString();

            if (string.IsNullOrEmpty(password))
                return new ValidationResult(false, "Пароль не может быть пустым");

            if (password.Length < 8)
                return new ValidationResult(false, "Пароль должен содержать минимум 8 символов");

            // Проверка на наличие цифр
            if (!password.Any(char.IsDigit))
                return new ValidationResult(false, "Пароль должен содержать цифры");

            // Проверка на наличие букв в верхнем регистре
            if (!password.Any(char.IsUpper))
                return new ValidationResult(false, "Пароль должен содержать заглавные буквы");

            // Проверка на наличие букв в нижнем регистре
            if (!password.Any(char.IsLower))
                return new ValidationResult(false, "Пароль должен содержать строчные буквы");

            // Проверка на наличие специальных символов
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                return new ValidationResult(false, "Пароль должен содержать специальные символы");

            return ValidationResult.ValidResult;
        }
    }
}