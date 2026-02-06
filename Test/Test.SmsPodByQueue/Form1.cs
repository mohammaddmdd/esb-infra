using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.Util;
using Newtonsoft.Json;

namespace Test.SmsPodByQueue
{
    public partial class Form1 : Form
    {
        protected static AutoResetEvent semaphore = new AutoResetEvent(false);
        public Form1()
        {
            InitializeComponent();
            txt_smsType.Text = "0";
            //txt_peerName.Text="notif-sandbox";
            txt_peerName.Text="notification";
            //txt_uri.Text = "tcp://10.56.16.25:61616";//SandBox
            txt_uri.Text = "failover:(tcp://10.0.77.101:61616,tcp://10.0.77.102:61616,tcp://10.0.77.103:61616,tcp://10.0.77.104:61616,tcp://10.0.77.105:61616,tcp://10.0.77.106:61616)";
            //txt_uri.Text = "failover:(tcp://10.20.17.96:61616,tcp://10.20.17.97:61616,tcp://10.20.17.95:61616,tcp://10.20.17.174:61616,tcp://10.20.17.175:61616,tcp://10.20.17.176:61616)";
            txt_token.Text = "40eb3cc9f1b64bd9a9c574ca4d4ed18d";
            txt_Wq.Text = "PasargadIn";
            txt_Rq.Text = "PasargadOut";
            txt_Body.Text = "تست پیامک";
            txt_ServiceName.Text = "esb1";
            txt_user.Text = "dotin_sms";
            txt_pass.Text = "5yDRIEtPfUUI";
            txt_listenTime.Text = "2";
        }

        private void Btn_send_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_mobile.Text))
            {
                MessageBox.Show("Mobile Number!!!!");
                return;
            }
            txt_Res.Text = "Waiting for Res .....";
            var req = CreatePodRequest();
            IConnection connection=null;
            ISession session = null;
            IMessageProducer producer = null;
            IMessageConsumer consumer = null;
            string msg=string.Empty;
            IDestination producerDestination = null, consumerDestination = null;
            try
            {
                var connectionFactory = new ConnectionFactory(txt_uri.Text)
                {
                    AsyncSend = true,
                    UserName = txt_user.Text,
                    Password = txt_pass.Text
                };
                connection = connectionFactory.CreateConnection();
                connection.Start();
                session = connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
                producerDestination = SessionUtil.GetDestination(session, txt_Wq.Text);
                consumerDestination = SessionUtil.GetDestination(session, txt_Rq.Text);
                producer = session.CreateProducer(producerDestination);
                consumer = session.CreateConsumer(consumerDestination);
                consumer.Listener += delegate (IMessage message)
                {
                    
                    try
                    {
                        switch (message)
                        {
                            case IBytesMessage byteMessage:
                                {
                                    msg = byteMessage.Content.ConvertToString();
                                    break;
                                }
                            default:
                                break;
                        }

                        message.Acknowledge();
                        semaphore.Set();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                };

                var request = session.CreateBytesMessage(Encoding.UTF8.GetBytes(req));
                
                producer.Send(request);
              
                semaphore.WaitOne(int.Parse(txt_listenTime.Text)*60000, true);
                txt_Res.Text = string.IsNullOrEmpty(msg)?"No Response": msg;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
            finally
            {
                try
                {
                    producerDestination?.Dispose();
                    consumerDestination?.Dispose();

                    producer?.Dispose();
                    consumer?.Dispose();

                    session?.Close();
                    session?.Dispose();

                    connection?.Close();
                    connection?.Dispose();
                }
                catch 
                {
                }
            }

        }


        public string CreatePodRequest()
        {
            var reqStep5 = new RequestFifthWrapper
            {
                content = txt_Body.Text,
                mobileNumbers = txt_mobile.Text.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries),
                scheduler = null
            };
            var reqStep4 = new RequestFourthWrapper
            {
                content = reqStep5,
                smsTypeId = long.Parse(txt_smsType.Text),
                trackerId = Guid.NewGuid().ToString().Replace("-", ""),
                serviceName = txt_ServiceName.Text
            }.ToSafeJson();

            var reqStep3 = new RequestThirdWrapper
            {
                body = reqStep4,
                headers = new RequestHeaders { apiToken = new List<string> { txt_token.Text } },
                method = "POST",
                uri = "/service/sms/"
            }.ToSafeJson();

            var reqStep2 = new RequestSecondWrapper
            {
                content = reqStep3,
                peerName = txt_peerName.Text,
                ttl = 60000
            }.ToSafeJson();

            return new RequestFirstWrapper
            {
                content = reqStep2,
                type = 3
            }.ToSafeJson();
        }

       
    }

    public static class Common
    {
        public static string ConvertToString(this byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }

        public static string ToSafeJson(this object obj)
        {
            var result = "";
            try
            {
                result = JsonConvert.SerializeObject(obj, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
            }

            return result;
        }

    }

    public class RequestHeaders
    {
        public IList<string> apiToken { get; set; }
    }

    public class RequestFifthWrapper
    {
        public string content { get; set; }
        public IList<string> mobileNumbers { get; set; }
        public string scheduler { get; set; }
    }

    public class RequestFourthWrapper
    {
        public RequestFifthWrapper content { get; set; }
        public string sreviceName { get; set; }
        public long smsTypeId { get; set; }
        public string trackerId { get; set; }
        public string serviceName { get; set; }
    }

    public class RequestThirdWrapper
    {
        public string uri { get; set; }
        public string method { get; set; }
        public RequestHeaders headers { get; set; }
        public string body { get; set; }
    }

    public class RequestSecondWrapper
    {
        public string content { get; set; }
        public string peerName { get; set; }
        public long ttl { get; set; }
    }

    public class RequestFirstWrapper
    {
        public int type { get; set; } = 3;
        public string content { get; set; }

    }
}
