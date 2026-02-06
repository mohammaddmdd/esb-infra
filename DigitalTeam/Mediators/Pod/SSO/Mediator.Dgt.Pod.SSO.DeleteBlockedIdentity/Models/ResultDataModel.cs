namespace Mediator.Dgt.Pod.SSO.DeleteBlockedIdentity.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public static ResultData Create(string referenceNumber)
        {
            if (referenceNumber == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = referenceNumber
            };
        }
    }
}