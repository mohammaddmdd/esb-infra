//using System.Threading.Tasks;
//using Infrastructures.EventDispatcher;
//using Infrastructures.CircuitBreaker.Events;
//using Infrastructures.ConfigProvider.DependencyInjection.Contracts;

//namespace ServiceBus.ApiGateway.Business.MessageQueue
//{
//    public class CircuitStateMonitor : ICircuitStateMonitor
//    {
//        private readonly IEventListener _listener;
//        private readonly IScopedInstanceFactory _scopedInstanceFactory;

//        public CircuitStateMonitor(IEventListener listener, IScopedInstanceFactory scopedInstanceFactory)
//        {
//            _listener = listener;
//            _scopedInstanceFactory = scopedInstanceFactory;
//        }

//        public CircuitStateMonitor()
//        {
//            _listener.Register(new DelegateEventHandler<CircuiteOpened>(a => {
//                if (a.IsStateOpenedByCircuitMonitoring)
//                    return;

//                var finder = _scopedInstanceFactory.Create<IBrokenApiFinder>();
//                Task.Run(() => finder.FindBasedOnBrokenMediator(a.CircuitBreaker));
//            }));
//        }
//    }
//}

