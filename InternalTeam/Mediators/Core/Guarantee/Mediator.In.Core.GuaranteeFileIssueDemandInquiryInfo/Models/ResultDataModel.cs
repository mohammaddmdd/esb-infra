using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.GuaranteeFileIssueDemandInquiryInfo.Models
{
    public class ResultDataModel
    {
        public string DemandIdentifier { get; set; }
        public string DemandStatus { get; set; }
        public string DemandLastReturnCode { get; set; }
        public string GuaranteeFileNumber { get; set; }
        public string GuaranteeFileStatus { get; set; }
        public string GuaranteeFileIssueDate { get; set; }
        public string GuaranteeFileExpireDate { get; set; }
        public string SepamCode { get; set; }
        public string CustomId { get; set; }

        public async static Task<ResultDataModel> Create(ResponseModel response, IRequestManager requestManager)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DemandIdentifier = response.DemandIdentifier,
                DemandStatus = response.DemandStatus,
                DemandLastReturnCode = (await requestManager.GetThirdPartyResultMessages("Core", response.DemandLastReturnCode)).RsCode.ToSafeString(),
                GuaranteeFileNumber = response.GuaranteeFileNumber,
                GuaranteeFileStatus = response.GuaranteeFileStatus,
                GuaranteeFileIssueDate = response.GuaranteeFileIssueDate,
                GuaranteeFileExpireDate = response.GuaranteeFileExpireDate,
                SepamCode = response.SepamCode,
                CustomId = response.CustomId
            };
        }
    }
}
