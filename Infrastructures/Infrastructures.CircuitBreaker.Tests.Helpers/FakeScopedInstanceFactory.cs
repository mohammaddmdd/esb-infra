//using FakeItEasy;
//using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;

//namespace Infrastructures.CircuitBreaker.Tests.Helpers
//{
//    public class FakeScopedInstanceFactory : IScopedInstanceFactory
//    {
//        public object Instance { get; set; } = null;
//        public TScopedlifescycleInstance Create<TScopedlifescycleInstance>() where TScopedlifescycleInstance : class
//        {
//            if (Instance == null)
//                Instance = A.Fake<TScopedlifescycleInstance>();

//            return (TScopedlifescycleInstance)Instance;
//        }
//    }
//}
