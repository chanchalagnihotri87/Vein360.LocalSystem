using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Extensions.Configuration;
using Vein360.LocalSystem.Application.Common.Constants;
using Microsoft.Data.SqlClient;
using Vein360.LocalSystem.Application.Common.Extensions;


namespace Vein360.LocalSystem.Application.Features.CreateReplenishment
{
    public class CreateReplenishmentRequestHandler : IRequestHandler<CreateReplenishmentRequest, int>
    {
        private readonly IConfiguration _configruation;

        public CreateReplenishmentRequestHandler(IConfiguration configuration)
        {
            _configruation = configuration;
        }
        public Task<int> Handle(CreateReplenishmentRequest request, CancellationToken cancellationToken)
        {
            int replenishmentOrderId = 0;

            string connectionString = _configruation.GetConnectionString(StringConstants.LocalSystemConnectionStringName)!;

            SqlConnection conn = new SqlConnection(connectionString);
            
            try
            {
                SqlCommand cmd = new SqlCommand("Replenishments_CreateFromApprovedCustomerRequest", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClinicId", request.ClinicId);
                cmd.Parameters.AddWithValue("@ReplenishmentType", request.ContainerType.ToDescriptionString());
                cmd.Parameters.AddWithValue("@ItemId", request.ContainerType.ToItemId());
                cmd.Parameters.AddWithValue("@portalKey", request.DonationContainerId);
                cmd.Parameters.AddWithValue("@ApprovedBy", request.ApprovedBy);
                cmd.Parameters.AddWithValue("@QtyApproved", request.ApprovedQty);
                
                conn.Open();

                var result = cmd.ExecuteScalar();

                replenishmentOrderId = Convert.ToInt32(result);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                
            }

            return Task.FromResult(replenishmentOrderId);
        }
    }
}
