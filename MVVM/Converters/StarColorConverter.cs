using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Converters
{
    public class StarColorConverter : IMultiValueConverter
    {
        // values[0] = Rating (int), values[1] = Index stella (int)
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var gold = Color.FromArgb("#FFD700");
            var gray = Color.FromArgb("#D3D3D3");

            if (values.Length >= 2 &&
                values[0] is int rating &&
                values[1] is int index)
            {
                return index <= rating ? gold : gray;
            }
            return gray;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => Array.Empty<object>();
    }
}
