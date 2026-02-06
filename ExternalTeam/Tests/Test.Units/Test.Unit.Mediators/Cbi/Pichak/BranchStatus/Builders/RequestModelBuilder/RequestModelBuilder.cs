using Mediator.Pichak.BranchStatus;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public static PichakRequest CreateSuccess(RequestModel request)
        {
            return new PichakRequest()
            {
                branchUserId1 = request.BranchUserId1,
                branchUserId2 = request.BranchUserId2,
                description = request.Description,
                fromIban = request.FromIban,
                newStatus = request.NewStatus,
                sayadId = request.SayadId,
            };
        }
    }
}
