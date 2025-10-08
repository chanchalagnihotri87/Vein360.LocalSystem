using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vein360.LocalSystem.Application.Common.Enums;

namespace Vein360.LocalSystem.Application.Features.CreateReplenishment
{
    public record CreateReplenishmentRequest(int ClinicId,DonationContainerType ContainerType, int ApprovedQty, int DonationContainerId, string ApprovedBy) : IRequest<int>
    {
    }
}
