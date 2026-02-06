using System.Linq;
using Mediator.Ex.Cbi.PodIbanInquiry.Result.Models;


namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryResult.Builders.ResultModels
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(PodResponse response, string originalKey)
        {
            return new ResultData()
            {
                RequestedIban = response.ResultData?.Result?.RequestedIban,
                ReferenceNumber = response.ResultData?.Result?.ReferenceNumber,
                OriginalKey = originalKey,
                AccountNumber = response.ResultData?.Result?.AccountNumber,
                AccountStatus = response.ResultData?.Result?.AccountStatus,
                AccountComment = response.ResultData?.Result?.AccountComment,
                AccountOwners = response.ResultData?.Result?.AccountOwners?.Where(o => !string.IsNullOrWhiteSpace(o.FirstName) || !string.IsNullOrWhiteSpace(o.LastName)).Select(ResultAccountOwner.Set).ToList(),
                PaymentCode = response.ResultData?.Result?.PaymentCode,
                PaymentCodeValid = response.ResultData?.Result?.PaymentCodeValid,
                //Reserve01 = response.ResultData.Result.Reserve01,
                //Reserve02 = response.ResultData.Result.Reserve02,
                //Reserve03 = response.ResultData.Result.Reserve03
            };
        }
    }
}
