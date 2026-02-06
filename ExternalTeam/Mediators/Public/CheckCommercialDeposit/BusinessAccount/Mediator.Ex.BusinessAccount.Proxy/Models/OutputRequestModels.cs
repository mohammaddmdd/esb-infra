

namespace Mediator.Ex.BusinessAccount.Proxy.Models
{
    public class OutputRequest
    {
        public string ShebaID { get; set; }
        public string BusinessStatus { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest 
            { 
                ShebaID = inputRequest.ShebaID,
                BusinessStatus = inputRequest.BusinessStatus
            };
        }
    }
}
