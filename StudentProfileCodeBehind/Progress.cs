using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace StudentProfileCodeBehind
{    
    public class ProgressSumConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length == 0)
                return 0.0;

            const int totalFields = 10;
            int filledFields = 0;

            foreach (var value in values)
            {
                if (value is string str && !string.IsNullOrEmpty(str))
                    filledFields++;  
                // Для строковых полей: FirstName, LastName, Gender, Email, Phone, Course, Specialization, PhotoPath
                else if (value is double doubleValue && doubleValue > 0)  
                    // Для Grade (слайдер, >=0 чтобы 0 считалось заполненным)
                    filledFields++;
                else if (value is DateTime?)  // Для DateOfBirth — без pattern matching
                {
                    var dateValue = (DateTime?)value;  // Явное приведение
                    if (dateValue.HasValue)
                        filledFields++;
                }
            }

            double progress = (filledFields / (double)totalFields) * 100;
            return Math.Round(progress, 2);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
