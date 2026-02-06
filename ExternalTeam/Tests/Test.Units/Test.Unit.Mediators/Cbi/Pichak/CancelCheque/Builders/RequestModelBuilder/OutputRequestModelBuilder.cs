using Mediator.Pichak.CancelCheque.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static OutputRequest Create(InputRequest request)
        {
            return new OutputRequest()
            {
                SayadId = request.SayadId,
                CancelDescription = request.CancelDescription,
                CancelDate = request.CancelDate,
                Canceller = new PichakCanceller
                {
                    IdCode = request.Canceller.IdCode,
                    IdType = request.Canceller.IdType,
                    ShahabId = request.Canceller.ShahabId,
                },
                CancellerAgent = new PichakCancellerAgent
                {
                    IdCode = request.CancellerAgent.IdCode,
                    IdType = request.CancellerAgent.IdType,
                    ShahabId = request.CancellerAgent.ShahabId,
                }
            };
        }
    }
}
