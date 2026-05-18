using SMS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Extensions
{
    public static class BloodGroupExtensions
    {
        public static string ToDisplay(this BloodGroup bloodGroup)
        {
            return bloodGroup switch
            {
                BloodGroup.APositive => "A+",
                BloodGroup.ANegative => "A-",

                BloodGroup.BPositive => "B+",
                BloodGroup.BNegative => "B-",

                BloodGroup.ABPositive => "AB+",
                BloodGroup.ABNegative => "AB-",

                BloodGroup.OPositive => "O+",
                BloodGroup.ONegative => "O-",

                _ => "Unknown"
            };
        }
    }
}
