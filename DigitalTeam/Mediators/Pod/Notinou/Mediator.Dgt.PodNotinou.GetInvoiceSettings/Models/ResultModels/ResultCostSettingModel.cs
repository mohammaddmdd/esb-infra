using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultCostSetting
    {
        public long? Max { get; set; }

        public string MaxDescription { get; set; }

        public long? Min { get; set; }

        public string MinDescription { get; set; }

        public static ResultCostSetting Create(ResponseCostSetting data)
        {
            if (data == null)
                return null;

            return new ResultCostSetting()
            {
                Max = data.Max,
                MaxDescription = data.MaxDescription,
                Min = data.Min,
                MinDescription = data.MinDescription
            };
        }
    }
}
