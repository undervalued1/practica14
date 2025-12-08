using System;
using System.Globalization;
using System.Windows.Data;

namespace WPF_praktikaa7.Converters
{
    public class BooleanToRoleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool boolValue && boolValue ? "Модератор" : "Участник";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}