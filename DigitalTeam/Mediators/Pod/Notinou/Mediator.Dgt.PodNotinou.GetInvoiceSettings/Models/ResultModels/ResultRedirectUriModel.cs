using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultRedirectUri
    {
        public string RedirectUri { get; set; }

        public string State { get; set; }

        public static ResultRedirectUri Create(ResponseRedirectUri data)
        {
            if (data == null)
                return null;

            return new ResultRedirectUri
            {
                RedirectUri = data.RedirectUri,
                State = data.State
            };
        }
    }
}
