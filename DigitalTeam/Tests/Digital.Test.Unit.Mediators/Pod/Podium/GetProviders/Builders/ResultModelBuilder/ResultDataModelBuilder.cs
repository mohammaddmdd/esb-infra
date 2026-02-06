using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResultModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviders.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Count = response.Count,
                ReferenceNumber = response.ReferenceNumber,
                Ott = response.Ott,
                Result = Create(response.Result)
            };
        }

        private static List<ResultProvider> Create(ResponseResult data)
        {
            if (data == null)
                return null;

            return JsonConvert.DeserializeObject<ResponseInnerResultQuotes>(data?.Result)?.Quotes?.Select(s => new ResultProvider
            {
                DiscountValue = s.DiscountValue,
                FromHours = s.FromHours,
                ToHours = s.ToHours,
                ServiceType = s.ServiceType,
                ServiceTypeLabel = s.ServiceTypeLabel,
                Price = s.Price,
                SalePrice = s.SalePrice,
                ProviderCode = s.ProviderCode,
                ProviderName = s.ProviderName,
                ProviderLogo = s.ProviderLogo
            }).ToList();
        }

    }
}
