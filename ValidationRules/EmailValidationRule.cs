using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace WPF_praktikaa7.ValidationRules
{
    public class EmailValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var email = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(email))
                return new ValidationResult(false, "Email не может быть пустым");

            if (!email.Contains("@"))
                return new ValidationResult(false, "Email должен содержать символ @");

            return ValidationResult.ValidResult;
        }
    }
}