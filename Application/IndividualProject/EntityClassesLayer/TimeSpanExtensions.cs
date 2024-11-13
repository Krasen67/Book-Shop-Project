using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    internal static class TimeSpanExtensions
    {
        public static string ShowAsHoursAndMinutes(this TimeSpan value)
        {
            return $"{value.Days * 24 + value.Hours} hours :{value.Minutes} minutes";
        }
    }
}
