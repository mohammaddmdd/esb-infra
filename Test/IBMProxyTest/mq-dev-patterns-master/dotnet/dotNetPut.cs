/*
* (c) Copyright IBM Corporation 2018
*
* Licensed under the Apache License, Version 2.0 (the "License");
* you may not use this file except in compliance with the License.
* You may obtain a copy of the License at
*
* http://www.apache.org/licenses/LICENSE-2.0
*
* Unless required by applicable law or agreed to in writing, software
* distributed under the License is distributed on an "AS IS" BASIS,
* WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
* See the License for the specific language governing permissions and
* limitations under the License.
*/


using Serilog;
using System.Collections.Concurrent;

namespace ibmmq_samples
{
    class SimpleProducer
    {
        static XMSFactoryFactory factoryFactory;
        static IConnectionFactory cf;
        static IConnection connectionWMQ;
        static ISession sessionWMQ;
        static IDestination destination;
        static IMessageProducer producer;

        private Env env = new Env();

        private const String simpleMessage = "This is a simple message from XMS.NET producer";
        private JsonMessage xmsJson = new JsonMessage("This is a simple put and your lucky number is ");

        public static void Put()
        {
            Log.Information("===> START of Simple Producer sample for WMQ transport <===\n");
            try
            {
                SimpleProducer simpleProducer = new SimpleProducer();
                if (simpleProducer.env.EnvironmentIsSet())
                    simpleProducer.SendMessage();
            }
            catch (XMSException ex)
            {
                Log.Information("XMSException caught: {0}", ex);
                if (ex.LinkedException != null)
                {
                    Log.Information("Stack Trace:\n {0}", ex.LinkedException.StackTrace);
                }
                Log.Information("Sample execution  FAILED!");
            }
            catch (Exception ex)
            {
                Log.Information("Exception caught: {0}", ex);
                Log.Information("Sample execution  FAILED!");
            }
            Log.Information("===> END of Simple Producer sample for WMQ transport <===\n\n");
        }

        void SendMessage()
        {

            IDestination replyTo = null;
            ITextMessage textMessage;
            if (producer == null)
            {
                // Get an instance of factory.
                factoryFactory = XMSFactoryFactory.GetInstance(XMSC.CT_WMQ);

                // Create WMQ Connection Factory.
                cf = factoryFactory.CreateConnectionFactory();
                cf.SetIntProperty(XMSC.ASYNC_EXCEPTIONS, XMSC.ASYNC_EXCEPTIONS_CONNECTIONBROKEN);//ASYNC_EXCEPTIONS_DEFAUL = ASYNC_EXCEPTIONS_ALL = -1
                // Set the properties
                ConnectionPropertyBuilder.SetConnectionProperties(cf, env);

                // Create connection.
                connectionWMQ = cf.CreateConnection();
                connectionWMQ.ExceptionListener = new ExceptionListener(OnException);
                Log.Information("Connection created");

                // Create session
                sessionWMQ = connectionWMQ.CreateSession(false, AcknowledgeMode.AutoAcknowledge);
                Log.Information("Session created");


                //replyTo = sessionWMQ.CreateQueue("DynamicQueue");

                // Create destination
                destination = sessionWMQ.CreateQueue("InBondQ001");//env.Conn.queue_name);
                Log.Information("Destination created");

                // Create producer
                producer = sessionWMQ.CreateProducer(destination);
                Log.Information("Producer created");

                // Start the connection to receive messages.
                connectionWMQ.Start();
                Log.Information("Connection started");

            }

            // Create a text message and send it.
            textMessage = sessionWMQ.CreateTextMessage();
            textMessage.Text = "{ Body :{\"email\": \"aeeeeeen@e.com\"}, Route: \"routh\", Method : \"put\", CoRelationId : \"1233\", Claim : \"\" }";//$"time : {DateTime.Now}";//xmsJson.ToJsonString();
            textMessage.JMSDeliveryMode = DeliveryMode.Persistent;
            textMessage.JMSReplyTo = replyTo;

            producer.Send(textMessage);
            Log.Information("Message sent");

            // Cleanup
            //producer.Close();
            //destination.Dispose();
            //sessionWMQ.Dispose();
            //connectionWMQ.Close();
        }

        private void OnException(Exception ex)
        {
            var exC = (XMSException)ex;
            var f = exC.Message.ToString();
            var f2 = exC.LinkedException.Message.ToString();
            var g = exC.GetType();
        }


    }




	class SimpleProducer2
	{
		static XMSFactoryFactory factoryFactory;
		static IConnectionFactory cf;
		static IConnection connectionWMQ;
		static ISession sessionWMQ;
		static IDestination destination;
		static ConcurrentDictionary<string, IMessageProducer> producers = new();

		private Env env = new Env();

		private const String simpleMessage = "This is a simple message from XMS.NET producer";
		private JsonMessage xmsJson = new JsonMessage("This is a simple put and your lucky number is ");

		private static int msgNum = 0;

		public static string Put(int msgNumParam, string qnameParam, string msgParam)
		{
			Log.Information("===> START of Simple Producer sample for WMQ transport <===\n");
			try
			{
				msgNum = msgNumParam;

				SimpleProducer2 simpleProducer = new SimpleProducer2();
				if (simpleProducer.env.EnvironmentIsSet())
					simpleProducer.SendMessage(qnameParam, msgParam);

				return "done";
			}
			catch (XMSException ex)
			{
				var err = $"XMSException caught: {ex}";
				if (ex.LinkedException != null)
				{
					err += $"Stack Trace:\n {ex.LinkedException?.StackTrace?.ToString()}";
				}
				return err;
			}
			catch (Exception ex)
			{
				return ex.Message;
				Log.Information("Exception caught: {0}", ex);
				Log.Information("Sample execution  FAILED!");
			}
			
			Log.Information("===> END of Simple Producer sample for WMQ transport <===\n\n");
		}

		void SendMessage(string qname, string msg)
		{

			IDestination replyTo = null;
			ITextMessage textMessage;

            if (!producers.TryGetValue(qname, out var producer))
			{
				// Get an instance of factory.
				if(factoryFactory == null)
					factoryFactory = XMSFactoryFactory.GetInstance(XMSC.CT_WMQ);

				// Create WMQ Connection Factory.
				if (cf == null)
				{
					cf = factoryFactory.CreateConnectionFactory();
					cf.SetIntProperty(XMSC.ASYNC_EXCEPTIONS, XMSC.ASYNC_EXCEPTIONS_CONNECTIONBROKEN);//ASYNC_EXCEPTIONS_DEFAUL = ASYNC_EXCEPTIONS_ALL = -1
				}
																								 // Set the properties
				ConnectionPropertyBuilder.SetConnectionProperties(cf, env);

				// Create connection.
				connectionWMQ = cf.CreateConnection();
				connectionWMQ.ExceptionListener = new ExceptionListener(OnException);
				Log.Information("Connection created");

				// Create session
				sessionWMQ = connectionWMQ.CreateSession(false, AcknowledgeMode.ClientAcknowledge);
				Log.Information("Session created");


				//replyTo = sessionWMQ.CreateQueue("DynamicQueue");

				// Create destination
				destination = sessionWMQ.CreateQueue(qname);//env.Conn.queue_name);//"InBondQ001"
				Log.Information("Destination created");

				// Create producer
				producer = sessionWMQ.CreateProducer(destination);
				Log.Information("Producer created");

				// Start the connection to receive messages.
				connectionWMQ.Start();
				Log.Information("Connection started");
				producers.TryAdd(qname, producer);
            }

			// Create a text message and send it.
			textMessage = sessionWMQ.CreateTextMessage();
			textMessage.Text = msg;//"{ Body :{\"email\": \"aeeeeeen@e.com\"}, Route: \"routh\", Method : \"put\", CoRelationId : \"1233\", Claim : \"\" }";//$"time : {DateTime.Now}";//xmsJson.ToJsonString();
			textMessage.JMSDeliveryMode = DeliveryMode.Persistent;
			textMessage.JMSReplyTo = replyTo;

			for (int i = 0; i < msgNum; i++)
			{
				textMessage.JMSCorrelationID = Guid.NewGuid().ToString();
				producer.Send(textMessage);
			}

			Log.Information("Message sent");

			// Cleanup
			//producer.Close();
			//destination.Dispose();
			//sessionWMQ.Dispose();
			//connectionWMQ.Close();
		}

		private void OnException(Exception ex)
		{
			var exC = (XMSException)ex;
			var f = exC.Message.ToString();
			var f2 = exC.LinkedException.Message.ToString();
			var g = exC.GetType();
		}


	}
}