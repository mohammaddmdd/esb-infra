using Mediator.Pichak.ChequeRevoke;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static PichakRequestModel Create(RequestModel requestModel)
        {
            return new PichakRequestModel()
            {
                sayadId = requestModel.SayadId,
                revokeDate = requestModel.RevokeDate,
                revoker = new PichakRevoker
                {
                    idCode = requestModel.Revoker.IdCode,
                    idType = requestModel.Revoker.IdType,
                    shahabId = requestModel.Revoker.ShahabId
                },
                revokerAgent = new PichakRevokerAgent
                {
                    idCode = requestModel.RevokerAgent.IdCode,
                    idType = requestModel.RevokerAgent.IdType,
                    shahabId = requestModel.RevokerAgent.ShahabId
                }
            };
        }
    }
}
