using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.ResultModels
{
    public class ResultProvider
    {
        public string ProviderCode { get; set; }

        public string ProviderName { get; set; }

        public string ProviderLogo { get; set; }

        public decimal? Price { get; set; }

        public decimal? SalePrice { get; set; }

        public decimal? DiscountValue { get; set; }

        public long? FromHours { get; set; }

        public long? ToHours { get; set; }

        public string ServiceType { get; set; }

        public string ServiceTypeLabel { get; set; }

        public static ResultProvider Create(ResponseInnerResultProvider data)
        {
            if (data == null)
                return null;

            return new ResultProvider
            {
                DiscountValue = data.DiscountValue,
                FromHours = data.FromHours,
                ToHours = data.ToHours,
                ServiceType = data.ServiceType,
                ServiceTypeLabel = data.ServiceTypeLabel,
                Price = data.Price,
                SalePrice = data.SalePrice,
                ProviderCode = data.ProviderCode,
                ProviderName = data.ProviderName,
                ProviderLogo = data.ProviderLogo
            };
        }
    }
}
