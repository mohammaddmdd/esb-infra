using Newtonsoft.Json;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResultModels;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;

namespace Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            var jResult = JsonConvert.DeserializeObject<ResponseInquiryDebit>(response?.Result?.Result);

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott, 
                InquiryDebitResult = new ResultInquiryDebit
                {
                        Amount = jResult.InquiryDebitResult.Amount,
                        Subscriber = jResult.InquiryDebitResult.Subscriber,
                        RefId = jResult.InquiryDebitResult.RefId,
                        BillId = jResult.InquiryDebitResult.BillId,
                        PayId = jResult.InquiryDebitResult.PayId,
                        Period = jResult.InquiryDebitResult.Period
                }
            };
        }
    }
}
