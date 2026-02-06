using IBM.XMS;
using IBM.XMS.Client.WMQ;

namespace ServiceBus.QueueProvider.IBM.ConnectionHandler
{
    public class Env
    {
        public class MQEndPoints
        {
            public List<ConnVariables> mq_endpoints = new List<ConnVariables>();
        }

        public class ConnVariables
        {
            public string ConnectionString { get; set; }
            public string Channel { get; set; } = null;
            public string GroupManager { get; set; } = null;
            public string Username { get; set; } = null;
            public string Password { get; set; } = null;
            public string CipherSpec { get; set; } = null;
            public string KeyRepository { get; set; } = null;
            public int ClientReconnectTimeout { get; set; } = WmqConstants.WMQ_CLIENT_RECONNECT_TIMEOUT_DEFAULT;//deault 1800
            public int AsyncExceptions { get; set; } = XMSC.ASYNC_EXCEPTIONS_ALL;//ASYNC_EXCEPTIONS_DEFAUL = ASYNC_EXCEPTIONS_ALL = -1, XMSC.ASYNC_EXCEPTIONS_CONNECTIONBROKEN = 1
            public bool ClientReconnect { get; set; } = true;
			//public string CCDT { get; set; } = "MQCCDTURL";
			//public string FILEPREFIX { get; set; } = "file://";
		}

		public MQEndPoints EndPoints = new MQEndPoints();
        private ConnVariables conn = null;

        internal ConnVariables Conn { get => conn; set => conn = value; }

        private bool AtLeast(int i)
        {
            if (i >= 0 && EndPoints != null && EndPoints.mq_endpoints != null && EndPoints.mq_endpoints.Count >= i)
            {
                return true;
            }
            return false;
        }

        public int NumberOfConnections()
        {
            if (AtLeast(1))
            {
                return EndPoints.mq_endpoints.Count;
            }
            return 0;
        }
    }
}
