using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<DetailResult> Detail { get; set; }

        public static ResultData Set(Data data)
        {
            if (data is null) 
                return null;

            return new ResultData
            {
                ReferenceNumber = data.ReferenceNumber,
                Detail = data.Detail.AnyNotNull() ? data.Detail.Select(DetailResult.Set).ToList() : null,
            };
        }
    }
}
