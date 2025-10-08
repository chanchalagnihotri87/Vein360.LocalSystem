using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vein360.LocalSystem.Application.Common.Enums;

namespace Vein360.LocalSystem.Application.Common.Extensions
{
    public static class EnumExtensions
    {
        public static string ToDescriptionString<T>(this T val) where T : Enum
        {
            var attributes = (DescriptionAttribute[])val
               .GetType()
               .GetField(val.ToString())
               .GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : string.Empty;
        }

        public static string ToItemId(this DonationContainerType val) {
            switch (val)
            {
                case DonationContainerType.HospitalKit:
                    return "VEN-10258";
                case DonationContainerType.CustomerShipper:
                    return "VEN-10064";
                case DonationContainerType.UrologyKit:
                    return "COM-10235";

            }

            return default;
        }
    }
}
