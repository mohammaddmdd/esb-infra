using System.Collections.Generic;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models
{
    public class OutputRequest
    {
        public List<string> SayadIds { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                SayadIds = inputRequest.SayadIds
            };
        }
    }
}
