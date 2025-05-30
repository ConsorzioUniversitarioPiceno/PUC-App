using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Converters
{
    public class DateSelectedEventArgsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateChangedEventArgs eventArgs)
            {
                return eventArgs.NewDate;
            }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Non è necessario implementare questo metodo per questo caso d'uso
            throw new NotImplementedException();
        }
    }
}
