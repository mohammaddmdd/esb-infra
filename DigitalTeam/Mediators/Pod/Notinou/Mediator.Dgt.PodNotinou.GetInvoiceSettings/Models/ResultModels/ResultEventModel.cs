using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultEvent
    {
        public string EventName { get; set; }

        public long? Id { get; set; }

        public static ResultEvent Create(ResponseEvent data)
        {
            if (data == null)
                return null;

            return new ResultEvent()
            {
                EventName = data.EventName,
                Id = data.Id
            };
        }
    }
}
