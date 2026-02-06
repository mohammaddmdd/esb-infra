using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResultModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Pod.PodDgt.PodBillInquiry.Builders.ResultDataModelBuilders
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            var dResult = JsonConvert.DeserializeObject<ResponseInnerResult>(response?.Result?.Result);
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                PodInvoiceBills = new List<ResultPodInvoiceBill>()
                {
                    new ResultPodInvoiceBill()
                    {
                        Amount = dResult.Data.Amount,
                        BillId = dResult.Data.BillId,
                        Date = dResult.Data.Date,
                        Info= dResult.Data.Info,
                        PayId= dResult.Data.PayId

                    }

                }
            };
        }
    }
}
