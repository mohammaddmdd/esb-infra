using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.OutputRequestModels
{
    public class OutputRequestDataTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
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