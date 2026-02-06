//using fakeiteasy;
//using infrastructures.circuitbreaker.circuits;
//using infrastructures.circuitbreaker.infra.configs;
//using infrastructures.datetimetravelprovider;
//using infrastructures.eventdispatcher;
//using microsoft.extensions.caching.memory;
//using servicebus.apigateway.newwebapi.tests.infrastructure.fixtures.fresh;
//using system;
//using system.collections.generic;

//namespace infrastructures.circuitbreaker.tests.helpers
//{

//    public class circuitbreakercontainerbuilder
//    {
//        #region properties & constructors
//        list<string> closedsateids = new list<string> { };
//        list<string> opensateids = new list<string> { };
//        list<string> halfopensateids = new list<string> { };
//        list<icircuitbreaker> circuites = new list<icircuitbreaker> { };

//        private int _failuretreshhold = 3;
//        private long _timetowait = 200000;
//        private long _refreshcache = 2000000;
//        private iclock _clock = new fakekclock(datetime.now);
//        private ieventpublisher _eventpublisher;
//        private ieventlistener _eventlistener = a.fake<ieventlistener>();
//        private imemorycache _memorycache = new memorycache(new memorycacheoptions());

//        private circuitbreakerconfigurations _circuitbreakerconfigurations;
//        private circuitbreakerbuilder _circuitbreakerbuilder;

//        public circuitbreakercontainerbuilder()
//        {
//            _circuitbreakerbuilder = new circuitbreakerbuilder();
//            _eventpublisher = a.fake<ieventpublisher>();
//        }
//        #endregion

//        public circuitbreakercontainerbuilder withclock(iclock clock)
//        {
//            _clock = clock;
//            return this;
//        }
//        public circuitbreakercontainerbuilder withcircuit(icircuitbreaker circuit)
//        {
//            circuites.add(circuit);
//            return this;
//        }
//        public circuitbreakercontainerbuilder withclosedstatecircuiteinlocalcache(string id)
//        {
//            closedsateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerbuilder withopenedstatecircuiteinlocalcache(string id)
//        {
//            opensateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerbuilder withhalfopenedstatecircuiteinlocalcache(string id)
//        {
//            halfopensateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerbuilder withlistener(ieventlistener listener)
//        {
//            _eventlistener = listener;
//            return this;
//        }

//        public circuitbreakercontainerbuilder withpublisher(ieventpublisher publisher)
//        {
//            _eventpublisher = publisher;
//            return this;
//        }

//        public circuitbreakercontainerbuilder withid(string id)
//        {
//            closedsateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerbuilder withhalfopenstateandid(string id)
//        {
//            halfopensateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerbuilder withopenstateandid(string id)
//        {
//            opensateids.add(id);
//            return this;
//        }

//        public circuitbreakercontainerwrapper build()
//        {
//            _circuitbreakerbuilder
//                .withtimetowait(_timetowait)
//                .withfailuretreshhold(_failuretreshhold)
//                .withrefreshfromcache(_refreshcache)
//                .witheventpublisher(_eventpublisher)
//                .withclock(_clock);
//            var circuitbreakerfactory = createcircuitbreakerfactory();
//            var cacheproviderfactory = createcacheproviderfactory();
//            var container = new circuitbreakercontainerwrapper(circuitbreakerfactory, _eventlistener, cacheproviderfactory, a.fake<icircuitbreakerrepository>());
//            fillcache(container);


//            return container;
//        }

//        private void fillcache(circuitbreakercontainerwrapper container)
//        {

//            closedsateids.foreach (id =>
//             {
//                 var circuit = _circuitbreakerbuilder.withid(id).build();
//                 container.addtocache((apicircuitbreaker)circuit);
//             }) ;

//            halfopensateids.foreach (id =>
//             {
//                 var circuit = _circuitbreakerbuilder.withid(id).createinhalfopenstate();
//                 container.addtocache((apicircuitbreaker)circuit);
//             }) ;

//            opensateids.foreach (id =>
//             {
//                 var circuit = _circuitbreakerbuilder.withid(id).createinopenstate();
//                 container.addtocache((apicircuitbreaker)circuit);
//             }) ;

//            circuites.foreach (circuit =>
//             {
//                 container.addtocache((apicircuitbreaker)circuit);
//             }) ;
//        }

//        private circuitbreakercacheproviderfactorywrapper createcacheproviderfactory()
//        {

//            var factory = new circuitbreakercacheproviderfactorywrapper(
//                _circuitbreakerconfigurations,
//                _clock,
//                _memorycache
//                );

//            return factory;
//        }

//        private circuitbreakerfactorywrapper createcircuitbreakerfactory()
//        {
//            _circuitbreakerconfigurations = new circuitbreakerconfigurations()
//            {
//                failuretreshhold = _failuretreshhold,
//                timetowait = _timetowait,
//                uselocalcacheadditiontoreddis = true,//todo temp
//                refreshfromcachetime = 10000//todo temp

//            };
//            var circuitbreakerfactory = new circuitbreakerfactorywrapper(_circuitbreakerconfigurations, _eventpublisher, _clock);
//            return circuitbreakerfactory;
//        }
//    }
//}
