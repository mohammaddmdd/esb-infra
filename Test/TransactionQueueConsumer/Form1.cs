using Apache.NMS;
using Apache.NMS.Util;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Windows.Forms;

namespace TransactionQueueConsumer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStartConsumer_Click(object sender, EventArgs e)
        {
            try
            {
                Uri connecturi = new Uri("activemq:tcp://10.100.8.22:12345");
                IConnectionFactory factory = new NMSConnectionFactory(connecturi);
                IConnection connection = factory.CreateConnection();
                ISession session = connection.CreateSession(AcknowledgementMode.ClientAcknowledge);
                IDestination destination = SessionUtil.GetDestination(session, "queue://Transactions");
                IMessageConsumer consumer = session.CreateConsumer(destination);
                connection.Start();
                labelConsumerStatus.Text = "Consumer Staterd...";

                consumer.Listener += delegate (IMessage message)
                {
                    var _message = message as IObjectMessage;
                    try
                    {
                        if (_message == null)
                        {

                        }
                        else
                        {
                            if (_message.Body is Transaction)
                            {
                                var transaction = (Transaction)_message.Body;
                                var transactionObject = transaction.TransactionObject;

                                switch (transactionObject)
                                {
                                    case DepositIssueTransactionType trObj:
                                        PopulateTextbox($"{transaction.TransactionId}:RasCode: {transaction.RsCode}, NationalCode: {trObj.NationalCode}, TransactionCode: {trObj.TransactionCode}");

                                        break;
                                    default:
                                        break;
                                }

                            }
                        }
                        message.Acknowledge();
                    }
                    catch (Exception)
                    {
                        ResendMsg(session, _message);
                    }
                };
            }
            catch (Exception exception)
            {
                throw;
            }
        }

        private static void ResendMsg(ISession session, IMessage msg)
        {
            var deadLetterQueue = new Apache.NMS.ActiveMQ.Commands.ActiveMQQueue("ActiveMQ.DLQ");
            IMessageProducer producer = session.CreateProducer(deadLetterQueue);
            producer.Send(msg);
        }

        private void PopulateTextbox(string value)
        {
            rtbResult.Invoke((MethodInvoker)delegate
            {
                // Running on the UI thread
                rtbResult.AppendText(Environment.NewLine + $"{value}");
            });
        }
    }
}
