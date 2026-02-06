using Mediator.Pichak.DynamicInfoInquiry;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public static ResultData Create(string traceId,List<Holder> holders)
        {
            var holderList = new List<ChequeHolder>();
            foreach (var item in holders)
            {
                holderList.Add(new ChequeHolder
                {
                    IdCode = item.IdCode,
                    Name = item.Name,
                    IdType = item.IdType,
                });
            }
            return new ResultData()
            {
                RequestTraceId = traceId,
                Holders = holderList
            };
        }
        public static ResultData CreateFailed(string traceId)
        {
            return new ResultData()
            {
                RequestTraceId = traceId,
            };
        }
    }
}
