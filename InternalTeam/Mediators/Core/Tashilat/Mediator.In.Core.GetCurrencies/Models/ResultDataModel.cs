using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetCurrencies.Models
{
    public class ResultDataModel
    {
        public List<GetCurrenciesResponse> Result { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.CurrencyVOList == null || responseModel.CurrencyVOList.GetCurrenciesResponseVO == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.CurrencyVOList?.GetCurrenciesResponseVO?.Select(g => new GetCurrenciesResponse
                {
                    IsoCode = g.IsoCode,
                    SwiftCode = g.SwiftCode,
                    CentralBankCode = g.CentralBankCode,
                    CurrencyName = g.CurrencyName,
                    CurrencyTypeName = g.CurrencyTypeName,
                    ForeignName = g.ForeignName,
                    RefrenceCurrencyName = g.RefrenceCurrencyName,
                    GlobalCode = g.GlobalCode,
                    MarketRate = g.MarketRate.ToSafeBool(),
                    Reference = g.Reference.ToSafeBool()
                }).ToList()
            };
        }
    }

    public class GetCurrenciesResponse
    {
        public string IsoCode { get; set; }
        public string SwiftCode { get; set; }
        public string CentralBankCode { get; set; }
        public string ForeignName { get; set; }
        public string CurrencyName { get; set; }
        public string RefrenceCurrencyName { get; set; }
        public string CurrencyTypeName { get; set; }
        public string GlobalCode { get; set; }
        public bool MarketRate { get; set; }
        public bool Reference { get; set; }
    }
}
