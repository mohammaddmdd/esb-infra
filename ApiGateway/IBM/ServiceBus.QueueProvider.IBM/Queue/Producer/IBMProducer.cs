using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Contract.IBM;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;

namespace ServiceBus.QueueProvider.IBM.Queue.Producer
{
    internal class IBMProducer : IRecreatable, IDisposable
    {
        #region properties & constructors
        private ILogger _logger;
        private IBMProducerConfig _config;

        //sensitive resources
        private ISession _session;
        private IDestination _destination;
        private IMessageProducer _producer;
        #endregion

        public bool CreateProducer(IBMConnectionHandler connectionHandler, IBMProducerConfig config, ILogger logger)
        {
            _logger = logger;
            _config = config;

            var connection = connectionHandler.GetOrCreateConnection();
            if (connection == null)
            {
                _logger.LogError($"can not creat producer wih name : {_config.QueueName}. connection is broken or disposed");
                return false;
            }

            var created = Create(connection);
            if(created) connectionHandler.AddReceatable(this);
            return created;
        }


        public bool Send(IBMReplyMessage replyModel)
        {
            if (string.IsNullOrWhiteSpace(replyModel.Message))
            {
                _logger.LogWarning($"ReplyMessage is null or empty. reply Q:{_config.QueueName}");
                return false;
            }

            try
            {
                var responseMessage = _session.CreateTextMessage();
                responseMessage.Text = replyModel.Message;
                responseMessage.JMSCorrelationID = replyModel.CorrelationID;
                SetProperties(replyModel, responseMessage);
                //_producer.TimeToLive
                _producer.Send(responseMessage);
                return true;
            }
            catch(XMSException ex)
            {
                _logger.LogError(ex, $"error sending msg : error:{ex.Message}. Eextracted exception : {ex.ToString()}");
                return false;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"error sending msg : error:{ex.Message}.");
                return false;
            }
        }

        public void Recreate(IConnection connection)
        {
            Dispose();
            Create(connection);
        }

        public void Dispose()
        {
            try
            {
                _producer?.Close();
                _producer?.Dispose();
                _producer = null;

                _destination?.Dispose();
                _destination = null;

                _session?.Close();
                _session?.Dispose();
                _session = null;
            }
            catch (XMSException ex)
            {
                _logger?.LogError(ex, $"error disposing IBMProducer : {ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"error disposing IBMProducer : {ex.Message}");
            }
        }

        #region private methods

        private bool Create(IConnection connection)
        {
            try
            {
                _session = connection.CreateSession(false, _config.AcknowledgeMode);
				_destination = _session.CreateQueue(_config.QueueName);
                _producer = _session.CreateProducer(_destination);
                return true;
            }
            catch (XMSException ex)
            {
                _logger?.LogError(ex, $"\"XMSException Code {ex.ErrorCode} - msg: {ex.Message}. Eextracted exception : {ex.ToString()}");
                Dispose();
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"error prosucer creation. ex : {ex.Message}");
                Dispose();
                return false;
            }
        }

        private void SetProperties(IBMReplyMessage model, IMessage responseMessage)
        {
            if (model.Properties == null || model.Properties.Count == 0)
                return;


            foreach (var prop in model.Properties)
            {
                switch (prop.Type)
                {

                    case IBMMqPropertyType.String:
                        {
                            responseMessage.SetStringProperty(prop.Name, (string)prop.Value);
                            break;
                        }
                    case IBMMqPropertyType.Bool:
                        {
                            responseMessage.SetBooleanProperty(prop.Name, Convert.ToBoolean(prop.Value));
                            break;
                        }
                    case IBMMqPropertyType.Int:
                        {
                            responseMessage.SetIntProperty(prop.Name, Convert.ToInt32(prop.Value));
                            break;
                        }
                    //case IBMMqPropertyType.DateTime:
                    //    {
                    //        var dateTime = Convert.ToDateTime(prop);
                    //        responseMessage.set(prop.Name, dateTime == DateTime.MinValue ? DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff") : dateTime.ToString());
                    //        break;
                    //    }
                    case IBMMqPropertyType.Long:
                        {
                            responseMessage.SetLongProperty(prop.Name, Convert.ToInt64(prop.Value));
                            break;
                        }
                    default:
                        break;
                }
            }
        }
        #endregion
    }
}
