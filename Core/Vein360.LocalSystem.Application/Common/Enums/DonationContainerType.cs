using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vein360.LocalSystem.Application.Common.Enums
{
    public enum DonationContainerType
    {
        [Description("Hospital Kit")]
        HospitalKit = 1,
        [Description("Shipper")]
        CustomerShipper = 2,
        [Description("Urology Kit")]
        UrologyKit = 3
    }
}
