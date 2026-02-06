using System.Linq;
using Mediator.Pichak.OwnerChequeStatus.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.OutputModelBuilder
{
    public class OutputDataModelBuilder
    {
        public OutputRequest CreateSuccessful(InputRequest request)
        {
            return new OutputRequest
            {
                IdCode = request.IdCode,
                IdType = request.IdType,
                SayadId = request.SayadId,
            };
        }
    }
}
