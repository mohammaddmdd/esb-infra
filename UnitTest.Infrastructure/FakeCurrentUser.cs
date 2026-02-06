using ServiceBus.ApiGateway.Core.Business;

namespace UnitTest.Infrastructure
{
    public class FakeCurrentUser : ICurrentUser
    {
        public int GetUserId()
        {
            return 10;
        }
    }

}
