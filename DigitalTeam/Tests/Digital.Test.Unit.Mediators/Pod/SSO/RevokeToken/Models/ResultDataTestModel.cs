namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public static ResultDataTest Create(string referenceNumber)
        {
            if (referenceNumber == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = referenceNumber,
            };
        }
    }
}
