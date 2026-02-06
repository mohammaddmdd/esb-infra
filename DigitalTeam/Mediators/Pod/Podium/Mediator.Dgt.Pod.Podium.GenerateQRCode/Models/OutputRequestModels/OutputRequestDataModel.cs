using Mediator.Dgt.Pod.Podium.GenerateQRCode.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.OutputRequestModels
{
    internal class OutputRequestData
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputData = new Dictionary<string, string>()
            {
                { "invoiceId", inputRequest.InvoiceId }
            };

            CommonHelper.AddOnNotNull(outputData, "extraContent", inputRequest.ExtraContent);

            return outputData;
        }
    }
}