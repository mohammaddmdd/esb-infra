using ServiceBus.ApiGateway.Core.Business;

namespace External.Test.Unit.Infrastructure
{
    public class FakeCurrentUser : ICurrentUser
    {
        public int GetUserId()
        {
            return 10;
        }
    }

}
