using System;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace WPF_praktikaa7.ValidationRules
{
    public class LoginValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var login = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(login))
                return new ValidationResult(false, "Логин не может быть пустым");

            if (login.Length < 5)
                return new ValidationResult(false, "Логин должен содержать минимум 5 символов");

            // Проверка на символы только буквы, цифры и подчеркивание
            if (!login.All(ch => char.IsLetterOrDigit(ch) || ch == '_'))
                return new ValidationResult(false, "Логин может содержать только буквы, цифры и символ подчеркивания");

            return ValidationResult.ValidResult;
        }
    }
}