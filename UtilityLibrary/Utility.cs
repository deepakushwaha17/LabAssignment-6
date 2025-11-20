using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLibrary
{
    public class Utility
    {
        public static string FormatText(string input)
        {
            return input.ToUpper();
        }
        public static bool ValidateNumber(string input)
        {
            return double.TryParse(input,out _);
        }
    }
}
