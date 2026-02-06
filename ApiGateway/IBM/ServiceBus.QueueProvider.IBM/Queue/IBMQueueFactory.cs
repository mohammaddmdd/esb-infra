using System.Collections;
using IBM.WMQ;
using IBM.WMQ.PCF;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue
{
    internal class IBMQueueFactory 
    {
        private ILogger _logger;

        internal bool CreateQueue(ILogger logger, string queuename, IBMConnectionConfig config)
        {
            _logger = logger;
            List<bool> created = [];
            bool oneQueueAtLeastCreated = true;
            
            try
            {
				PCFMessage createRequest = new PCFMessage(CMQCFC.MQCMD_CREATE_Q);
                createRequest.AddParameter(MQC.MQCA_Q_NAME, queuename);
                createRequest.AddParameter(MQC.MQIA_Q_TYPE, config.MQIA_Q_Type);
				createRequest.AddParameter(MQC.MQIA_DEF_PERSISTENCE, config.MQIA_DEF_PERSISTENCE);
				createRequest.AddParameter(MQC.MQCA_Q_DESC, "Created by " + Environment.UserName + " on " + DateTime.UtcNow.ToString("o"));
               
                var endpoints = config.ExtractIBMUri();
                endpoints.ForEach(endpoint => CreateQueue(queuename, config, endpoint, created, createRequest));

                if (created.Count == 0)
                {
                    oneQueueAtLeastCreated = false;
                    _logger.LogError($"failed to create Q: {queuename}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error to create Q : {queuename} - msg : {ex.Message}. details : {ex.ToString()}");
                oneQueueAtLeastCreated = false;
            }

            return oneQueueAtLeastCreated;
        }

        private void CreateQueue(string queuename, IBMConnectionConfig config, (string host, string port) endpoint, List<bool> created, PCFMessage createRequest)
        {
            PCFMessageAgent agent = null;
            MQQueueManager queueManager = null;
            try
            {
                Hashtable options = new Hashtable();
                options.Add(MQC.HOST_NAME_PROPERTY, endpoint.host);
                options.Add(MQC.PORT_PROPERTY, endpoint.port);

                options.Add(MQC.TRANSPORT_PROPERTY, config.TransportProperty.ToString());
				options.Add(MQC.CHANNEL_PROPERTY, config.ChannelName);
                options.Add(MQC.CONNECT_OPTIONS_PROPERTY, config.ConnectOptionsProperty); 

				options.Add(MQC.USER_ID_PROPERTY, config.Username);
                options.Add(MQC.PASSWORD_PROPERTY, config.Password);

                queueManager = new MQQueueManager(config.QueueManagername, options);
                agent = new PCFMessageAgent(queueManager);
                PCFMessage[] createResponses = agent.Send(createRequest);
                created.Add(true);
            }
            catch (PCFException ex) when (ex.ReasonCode == 4001 && ex.Message == "MQRCCF_OBJECT_ALREADY_EXISTS")
            {
                _logger.LogWarning($"Q : {queuename} already exists. addrs {endpoint.host}:{endpoint.port}");
                created.Add(true);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"error to create Q : {queuename} - addrs {endpoint.host}:{endpoint.port} - msg : {ex.Message}. details : {ex.ToString()}");
            }
            finally
            {
                Dispose(queueManager, agent);
            }
        }

        private void Dispose(MQQueueManager queueManager, PCFMessageAgent agent)
        {
            try
            {
                agent?.Disconnect();
                agent = null;

                queueManager?.Disconnect();
                queueManager = null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error to dispose agent or qmanager. msg : {ex.Message}");
            }
        }


        //createRequest.AddParameter(MQC.MQIA_MSG_DELIVERY_SEQUENCE, config.MQMDS_PRIORITY);//MQC.
        //createRequest.AddParameter(MQC.MQIA_BACKOUT_THRESHOLD, 2);
        //createRequest.AddParameter(MQC.MQCA_BACKOUT_REQ_Q_NAME, "REQ_Q_NAME");

        // createRequest.AddParameter(MQC.MQIA_MSG_DELIVERY_SEQUENCE, config.MQMDS_PRIORITY);
        // createRequest.AddParameter(MQC.MQCNO_RECONNECT_Q_MGR, MQC.MQMDS_PRIORITY);
        // MQCNO_RECONNECT_AS_DEF = 0;
        // MQCNO_RECONNECT = 16777216;
        // MQCNO_RECONNECT_DISABLED = 33554432;
        // MQCNO_RECONNECT_Q_MGR = 67108864;


        //// Delete queue
        // PCFMessage deleteRequest = new  PCFMessage( CMQCFC.MQCMD_DELETE_Q);
        //deleteRequest.AddParameter(IBM.WMQ.MQC.MQCA_Q_NAME, queueName);
        // PCFMessage[] deleteResponses = agent.Send(deleteRequest);
    }
}
