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

namespace Test.WriteReadActiveMq
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Application.DoEvents();
            txt_uri.Text = "tcp://localhost:61616";
            txt_user.Text = "admin";
            txt_pass.Text = "admin";
            txt_Wq.Text = "testRead";
            txt_Rq.Text = "testRead";
            txt_props.Text = "RequestId:test123456;WaitForResponse:false;CId:123456789";
            txt_timeToLive.Text = "2";
            txt_listenTime.Text = "2";
            txt_Body.Text = "test";

            comboBox1.DisplayMember = "Text";
            comboBox1.ValueMember = "Value";

            comboBox1.Items.Add(new ComboItem { Text = "HttpReq", Value = "0" });
            comboBox1.Items.Add(new ComboItem { Text = "QueueReq", Value = "1" });
            comboBox1.Items.Add(new ComboItem { Text = "DbReq", Value = "2" });
            comboBox1.Items.Add(new ComboItem { Text = "FtpReq", Value = "3" });
            comboBox1.Items.Add(new ComboItem { Text = "MailReq", Value = "4" });
            comboBox1.SelectedIndex = 2;
        }

        private void btn_Write_Click(object sender, EventArgs e)
        {
            btn_Write.Text = "write";

            if (string.IsNullOrEmpty(txt_Body.Text))
                return;
            IConnection connection = null;
            ISession session = null;
            IMessageProducer producer = null;
            IDestination producerDestination = null;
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
                producer = session.CreateProducer(producerDestination);

                var request = session.CreateTextMessage(txt_Body.Text);
                var props = txt_props.Text?.Split(';');
                if (props != null && props.Any())
                    foreach (var prop in props)
                    {
                        var p = prop.Split(':');
                        request.Properties.SetString(p[0], p[1]);
                    }

                txt_ReqId.Text = string.IsNullOrEmpty(txt_ReqId.Text) ? Guid.NewGuid().ToString().Replace("-", "") : txt_ReqId.Text;

                if (request.Properties["WaitForResponse"] == null)
                    request.Properties.SetBool("WaitForResponse", false);
                if (request.Properties["RequestId"] == null)
                    request.Properties.SetString("RequestId", txt_ReqId.Text);

                request.NMSCorrelationID = $"{Guid.NewGuid().ToString().Replace("-", "")}-{txt_ReqId.Text}";
                request.NMSPriority = MsgPriority.VeryHigh;

                request.NMSType = (comboBox1.SelectedItem as ComboItem)?.Value;
                request.NMSTimeToLive = TimeSpan.FromMinutes(Convert.ToDouble(txt_timeToLive.Text));

                producer.Send(request);

                btn_Write.Text = "write Success";
            }
            catch (Exception exception)
            {
                btn_Write.Text = "write Failed";
                MessageBox.Show(exception.Message);
            }
            finally
            {
                try
                {
                    producerDestination?.Dispose();

                    producer?.Dispose();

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

        private void btn_Read_Click(object sender, EventArgs e)
        {
            var check = MessageBox.Show("Are you sure to listen queue ", "yes", MessageBoxButtons.YesNo);
            if (check != DialogResult.Yes)
                return;
            Task.Run(() =>
            {
                IConnection connection = null;
                ISession session = null;
                IMessageConsumer consumer = null;
                IDestination consumerDestination = null;
                string msg = "";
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
                    consumerDestination = SessionUtil.GetDestination(session, txt_Rq.Text);
                    consumer = session.CreateConsumer(consumerDestination);
                    consumer.Listener += delegate (IMessage message)
                    {

                        try
                        {
                            switch (message)
                            {
                                case ITextMessage textMessage:
                                    {
                                        MessageBox.Show("Read From Q:\n" + textMessage.Text);
                                        break;
                                    }
                                default:
                                    break;
                            }

                            message.Acknowledge();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    };
                    Task.Delay(int.Parse(txt_listenTime.Text) * 60000).Wait();

                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
                finally
                {
                    try
                    {
                        session?.Close();
                        session?.Dispose();

                        connection?.Close();
                        connection?.Dispose();
                    }
                    catch
                    {
                    }
                }
            });

        }
    }

    public class ComboItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }
}
