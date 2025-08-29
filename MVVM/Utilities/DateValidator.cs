using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Utilities
{
    public static class DateValidator
    {
        public static bool IsSendTimeAllowed(DateTime date, TimeSpan time)
        {
            switch (date.DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return false;

                case DayOfWeek.Saturday:
                    return (time >= new TimeSpan(10, 0, 0) && time <= new TimeSpan(13, 0, 0)) ||
                           (time >= new TimeSpan(16, 0, 0) && time <= new TimeSpan(19, 0, 0));

                default: // Lunedì-Venerdì
                    return (time >= new TimeSpan(8, 0, 0) && time <= new TimeSpan(13, 0, 0)) ||
                           (time >= new TimeSpan(15, 0, 0) && time <= new TimeSpan(21, 0, 0));
            }
        }

    }
}
