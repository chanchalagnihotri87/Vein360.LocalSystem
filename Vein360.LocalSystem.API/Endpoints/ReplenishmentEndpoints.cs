
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Vein360.LocalSystem.Application.Common.Enums;
using Vein360.LocalSystem.Application.Features.CreateReplenishment;


namespace Vein360.LocalSystem.API.Endpoints
{
    public static class ReplenishmentEndpoints
    {
        public record CreateReplenishmentRequestData(int ClinicId, int ContainerType, int ApprovedQty, int DonationContainerId, string ApprovedBy);
        public static void MapReplenishmentEndpoints(this WebApplication app)
        {
            app.MapPost("/create-replenishment", async (CreateReplenishmentRequestData reqData, IMediator mediator) =>
            {
                var request = new CreateReplenishmentRequest(reqData.ClinicId, (DonationContainerType)reqData.ContainerType, reqData.ApprovedQty, reqData.DonationContainerId, reqData.ApprovedBy);

                var replenishmentOrderId = await mediator.Send(request);

                return Results.Ok(replenishmentOrderId);
            });
        }
    }
}
