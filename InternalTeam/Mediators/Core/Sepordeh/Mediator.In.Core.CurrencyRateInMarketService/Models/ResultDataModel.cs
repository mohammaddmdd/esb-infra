using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.CurrencyRateInMarketService.Models
{
    public class ResultData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<MapModel> Map { get; set; }

    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public static string SetSuccess(CurrencyRateInMarketServiceResultVO currencyRateInMarketServiceResult, Message message)
        {
            var result = new Result()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                
            };
            if (currencyRateInMarketServiceResult != null )
            {
                result.ResultData = new ResultDataModel()
                {
                    Result = new List<ResultData>()
                };
                foreach (var item in currencyRateInMarketServiceResult.ExchangeRateMapListVO.Entry)
                {
                    result.ResultData.Result.Add(new ResultData()
                    {
                        Id = item.CurrencyRateTableVO?.Id,
                        Name = item.CurrencyRateTableVO?.Name,
                        Map = item.Map.Entry.Select(e => new MapModel()
                        {
                            Long = e?.Long,
                            Currency = new CurrencyModel()
                            {
                                CentralBankCode = e.ExchangeRateVO?.Currency?.CentralBankCode,
                                GlobalCode = e.ExchangeRateVO?.Currency?.GlobalCode,
                                ForeignName = e.ExchangeRateVO?.Currency?.ForeignName,
                                MarketRate = e.ExchangeRateVO?.Currency?.MarketRate,
                                Name = e.ExchangeRateVO?.Currency?.Name,
                                Reference = e.ExchangeRateVO?.Currency?.Reference,
                                SwiftInfo = new SwiftInfoModel()
                                {
                                    IsoCode = e.ExchangeRateVO?.Currency?.SwiftInfo?.IsoCode,
                                    SwiftCode = e.ExchangeRateVO?.Currency?.SwiftInfo?.SwiftCode,
                                }
                            },
                            ExchangeRate = new ExchangeRateModel()
                            {
                                BuyRate = e.ExchangeRateVO?.BuyRate,
                                CallMoneyDeposit = e.ExchangeRateVO?.CallMoneyDeposit,
                                ExchangeRate = e.ExchangeRateVO?.ExchangeRate,
                                NineMonthDeposit = e.ExchangeRateVO?.NineMonthDeposit,
                                OneDayDeposit = e.ExchangeRateVO?.OneDayDeposit,
                                OneMonthDeposit = e.ExchangeRateVO?.OneMonthDeposit,
                                OneWeekDeposit = e.ExchangeRateVO?.OneWeekDeposit,
                                OneYearDeposit = e.ExchangeRateVO?.OneYearDeposit,
                                SellRate = e.ExchangeRateVO?.SellRate,
                                SixMonthDeposit = e.ExchangeRateVO?.SixMonthDeposit,
                                ThreeMonthDeposit = e.ExchangeRateVO?.ThreeMonthDeposit,
                            }
                        }).ToList()
                    });
                }

            }


            return result.ToJson();
        }
    }

    public class MapModel
    {
        public string Long { get; set; }
        public ExchangeRateModel ExchangeRate { get; set; }
        public CurrencyModel Currency { get; set; }

    }
    public class CurrencyRateTableModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class ExchangeRateModel
    {
        public string SellRate { get; set; }
        public string OneYearDeposit { get; set; }
        public string CallMoneyDeposit { get; set; }
        public string OneDayDeposit { get; set; }
        public string SixMonthDeposit { get; set; }
        public string NineMonthDeposit { get; set; }
        public string OneMonthDeposit { get; set; }
        public string ThreeMonthDeposit { get; set; }
        public string ExchangeRate { get; set; }
        public string OneWeekDeposit { get; set; }
        public string BuyRate { get; set; }

    }

    public class CurrencyModel
    {
        public string CentralBankCode { get; set; }
        public string ForeignName { get; set; }
        public string GlobalCode { get; set; }
        public string MarketRate { get; set; }
        public string Name { get; set; }
        public string Reference { get; set; }
        public SwiftInfoModel SwiftInfo { get; set; }
    }
    public class SwiftInfoModel
    {
        public string IsoCode { get; set; }
        public string SwiftCode { get; set; }
    }
}


