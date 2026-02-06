using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Test.Unit.Mediators.Internal.Core.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Models
{
    internal class InputRequestTest
    {
        public string ShebaID { get; set; }
        public string BusinessStatus { get; set; }

        internal static InputRequestTest Set(string[] uriSegments)
        {
            if (uriSegments == null || !uriSegments.Any() || uriSegments.Count() != 4)
                throw new MediatorException("InvalidUrl", 300);

            return new InputRequestTest()
            {
                ShebaID = uriSegments[2].Trim('/'),
                BusinessStatus = uriSegments[3].Trim('/')
            };
        }
    }
}
