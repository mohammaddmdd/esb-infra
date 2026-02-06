using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IsSelfTransfer.Models
{
    public class OutputRequestModel
    {
        public long AccountOwnerType { get; set; }
        public string NationalId { get; set; }
        public string LegalId { get; set; }
        public string ShebaId { get; set; }

        public static byte[] Create(long accountOwnerType, string nationalId, string legalId, string shebaId)
        {
            return new OutputRequestModel
            {
                AccountOwnerType = accountOwnerType,
                NationalId = nationalId,
                LegalId = legalId,
                ShebaId = shebaId

            }.ToJson().ConvertToBytes();
        }
    }
}
