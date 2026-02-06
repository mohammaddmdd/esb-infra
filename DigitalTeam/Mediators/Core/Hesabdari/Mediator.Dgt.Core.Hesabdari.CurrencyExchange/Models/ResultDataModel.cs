
using Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models.ResponseModels;

namespace Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models
{
    public class ResultData
    {
        public string FromAmount { get; set; }

        public string FromExchangeRate { get; set; }

        public string ToExchangeRate { get; set; }

        public string ToAmount { get; set; }

        public string ToSwiftCode { get; set; }

        public string FromSwiftCode { get; set; }



        public static ResultData Create(CurrencyExchangeResponseVO data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                FromAmount = data.FromAmount,
                FromExchangeRate = data.FromExchangeRate,
                ToExchangeRate = data.ToExchangeRate,
                ToAmount = data.ToAmount,
                ToSwiftCode = data.ToSwiftCode,
                FromSwiftCode = data.FromSwiftCode,
            };
        }
    }
}
