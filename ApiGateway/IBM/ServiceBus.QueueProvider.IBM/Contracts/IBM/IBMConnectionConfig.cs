using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.QueueProvider.Contract.IBM
{
    public class IBMConnectionConfig
    {
        public IBMConnectionConfig() { }

        public string Queuename { get; set; }
        public string ChannelName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int MaxReconnectionRetryCount { get; set; }
        public bool ClientReconnect { get; set; } = true;
		public string QueueManagername { get; set; }

		#region connection string
		private string _connectionString;
        private string _connectionStringOrig;
        public string ConnectionStringWithFailover { get; private set; }
        public string ConnectionString
        {
            get { return _connectionString; }
            set
            {
                var tmp = value?.Split(',');
                _connectionString = ConvertToIbmEndpointFormat(tmp?[0]);
                _connectionStringOrig = value;
                ConnectionStringWithFailover = ConvertToIbmEndpointFormatList(value);
            }
        }
        #endregion

        

        /// <summary>
        /// This is a connection to a local server. 
        /// "TRANSPORT_MQSERIES_BINDINGS"
        /// 
        /// For a remote server use 'TRANSPORT_MQSERIES_CLIENT' or
        /// 'TRANSPORT_MQSERIES_XACLIENT' or 
        /// 'TRANSPORT_MQSERIES_MANAGED'
        /// </summary>
        public IBMTransportProperty TransportProperty { get; set; } = IBMTransportProperty.TRANSPORT_MQSERIES;

        /// <summary>
        /// MQC.MQQT_LOCAL = 1
        /// </summary>
        public int MQIA_Q_Type { get; set; } = 1;

        /// <summary>
        /// MQC.MQCNO_STANDARD_BINDING = 0
        /// </summary>
        public int ConnectOptionsProperty { get; set; } = 0;

        /// <summary>
        /// MQPER_PERSISTENCE_AS_PARENT = -1;
        /// MQPER_NOT_PERSISTENT = 0;
        /// MQPER_PERSISTENT = 1;
        /// MQPER_PERSISTENCE_AS_Q_DEF = 2;
        /// MQPER_PERSISTENCE_AS_TOPIC_DEF = 2;
        /// </summary>
        public int MQIA_DEF_PERSISTENCE { get; set; } = 1;

        /// <summary>
        /// A CipherSpec identifies a combination of encryption algorithm and Message Authentication Code (MAC) algorithm.
        /// Both ends of a TLS connection must agree on the same CipherSpec to be able to communicate.
        /// When dealing with IBM MQ channels, you use a CipherSpec. 
        /// When dealing with Java channels, JMS channels, or MQTT channels you specify a CipherSuite
        /// more info: https://www.ibm.com/docs/en/ibm-mq/9.0?topic=tls-cipherspecs-ciphersuites
        /// </summary>
        public string CipherSpec { get; set; }

        /// <summary>
        /// The key repository for IBM MQ is a file. 
        /// certificate store
        /// </summary>
        public string KeyRepository { get; set; }

        /// <summary>
        /// ClientReconnectTimeout - deault 1800 sec
        /// </summary>
        /// 
        public int ClientReconnectTimeout { get; set; } = 1800;

        /// <summary>
        ///  the default value for the ConnectionFactory property ASYNCEXCEPTION default is ASYNC_EXCEPTIONS_ALL(-1).
        ///  if you change it to XMSC.ASYNC_EXCEPTIONS_CONNECTIONBROKEN(1), only exceptions that correspond to broken connection error codes are delivered to the ExceptionListener
        /// </summary>
        public int AsyncExceptions { get; set; } = -1;//ASYNC_EXCEPTIONS_DEFAUL = ASYNC_EXCEPTIONS_ALL = -1, XMSC.ASYNC_EXCEPTIONS_CONNECTIONBROKEN = 1

        #region public methods 
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(_connectionStringOrig) ||
                string.IsNullOrEmpty(Username) ||
                string.IsNullOrEmpty(Password) ||
                string.IsNullOrEmpty(QueueManagername) ||
                string.IsNullOrEmpty(ChannelName))
                return false;

            return true;
        }

        public List<(string host, string port)> ExtractIBMUri()
        {
            var endpoints = _connectionStringOrig.SplitString(",");

            var hostAndPorts = new List<(string, string)>();
            foreach (var endpoint in endpoints)
            {
                if (endpoint.Contains("_"))
                {
                    var hostPort = endpoint.Split("_");
                    var host = hostPort[0].Replace("-", ".");
                    hostAndPorts.Add((host, hostPort[1]));
                }
                else if(endpoint.Contains("("))
                {
                    var hostPort = endpoint.Replace(")", "");
                    var hostPortParts = hostPort.Split("(");
                    hostAndPorts.Add((hostPortParts[0], hostPortParts[1]));
                }
            }

            return hostAndPorts;
        }

        public IBMConnectionConfig Clone(string queuename)
        {
            return new IBMConnectionConfig
            {
                Queuename = queuename,
                AsyncExceptions = AsyncExceptions,
                ChannelName = ChannelName,
                CipherSpec = CipherSpec,
                ClientReconnect = ClientReconnect,
                ClientReconnectTimeout = ClientReconnectTimeout,
                ConnectionString = _connectionStringOrig,
                Username = Username,
                Password = Password,
                QueueManagername = QueueManagername,
                ConnectOptionsProperty = ConnectOptionsProperty,
                KeyRepository = KeyRepository,
                MaxReconnectionRetryCount = MaxReconnectionRetryCount,
                MQIA_DEF_PERSISTENCE = MQIA_DEF_PERSISTENCE,
                MQIA_Q_Type = MQIA_Q_Type,
                TransportProperty = TransportProperty,
            };
        }

        #endregion

        #region private methods
        //ibm template : 10.100.8.22(1414),10.100.8.22(1415),10.100.8.107(1416)
        private string ConvertToIbmEndpointFormat(string connectioString)
        {
            if (string.IsNullOrWhiteSpace(connectioString)) return null;

            if(connectioString.Contains("_"))
            {
                var hostPort = connectioString.Split("_");
                var host = hostPort[0].Replace("-", ".");
                return $"{host}({hostPort[1]})";
            }

            return connectioString;
        }

        private string ConvertToIbmEndpointFormatList(string connectionStringwithfailover)
        {
            if (string.IsNullOrWhiteSpace(connectionStringwithfailover)) return null;

            var connectionstrings = connectionStringwithfailover.Split(",").ToList();

            List<string> result = [];
            connectionstrings.ForEach(item => result.Add(ConvertToIbmEndpointFormat(item)));

            return string.Join(", ", result.ToArray());
        }
        #endregion

        #region commented
        // <summary>
        /// 0-9 => 0 is the highest priority and 9 is the lowest
        /// </summary>
        //public int Priority { get; set; } = 4; 

        //public int DeliveryMode { get; set; }

        /// <summary>
        /// A client channel definition table (CCDT) defines client connection channels and their attributes.
        ///Clients read this file to determine which queue managers to connect to.
        ///The CCDT file can be either JSON or binary format.
        ///host and port can be used instread of ccdt file
        /// </summary>
        //public string CCDT { get; set; } = "MQCCDTURL";

        /// <summary>
        /// FILEPREFIX : CCDT File's prefix to remove and load file in app
        /// </summary>
        //public string FILEPREFIX { get; set; } = "file://";

        /// <summary>
        /// The managed IBM MQ.NET client uses the Microsoft.NET Framework libraries to implement TLS secure socket protocols. 
        /// The System.NET.Security.SSLStream class from Microsoft is used for implementing Security (TLS) in IBM MQ.NET.
        ///
        /// The unmanaged IBM MQ.NET client mode already supports the TLS feature, which is based on C MQI (and GSKit).
        /// That is, the TLS operations are handled by the C MQI.In this case, GSKit implements the TLS secure socket protocols.
        /// </summary>
        //public bool IsManaged { get; set; } = true;

        #endregion
    }
}
