using System;
using System.Globalization;
using System.Windows.Data;

namespace StudentProfileCodeBehind
{
    public class GenderToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Преобразует значение Gender (строка) в bool для IsChecked
            // Например, если value == "Мужской" и parameter == "Мужской", возвращает true
            return value?.ToString() == parameter?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Обратное преобразование: если IsChecked true, возвращает parameter (например, "Мужской")
            return (bool)value ? parameter?.ToString() : null;
        }
    }
}