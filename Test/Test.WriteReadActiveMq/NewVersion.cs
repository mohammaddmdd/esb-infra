using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test.WriteReadActiveMq
{
    public partial class NewVersion : Form
    {
        BindingSource bindingSource = new BindingSource();
        public NewVersion()
        {
            InitializeComponent();
            Application.DoEvents();
            txt_Uri.Text = "tcp://localhost:61616";
            txt_username.Text = "admin";
            txt_password.Text = "admin";
            txt_writeQ.Text = "testWrite";
            //txt.Text = "testRead";
            txt_Properties.Text = "RequestId:test123456;WaitForResponse:false;CId:123456789";
            txt_TTL.Text = "2";
            //txt_listenTime.Text = "2";
            txt_Body.Text = "Enter some text here for the message body...";

            //comboBox1.DisplayMember = "Text";
            //comboBox1.ValueMember = "Value";
            var dt = new DataTable("response");
            dt.Columns.Add(new DataColumn("CorelationId", typeof(string)));
            dt.Columns.Add(new DataColumn("Text", typeof(string)));
            bindingSource.DataSource = dt;
        }

        private void btn_write_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Body.Text))
                return;
            IConnection connection = null;
            ISession session = null;
            IMessageProducer producer = null;
            IDestination producerDestination = null;
            try
            {
                var connectionFactory = new ConnectionFactory(txt_Uri.Text)
                {
                    AsyncSend = true,
                    UserName = txt_username.Text,
                    Password = txt_password.Text
                };
                connection = connectionFactory.CreateConnection();
                connection.Start();
                session = connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
                producerDestination = SessionUtil.GetDestination(session, txt_writeQ.Text);
                producer = session.CreateProducer(producerDestination);

                var request = session.CreateTextMessage(txt_Body.Text);
                var props = txt_Properties.Text?.Split(';');
                if (props != null && props.Any())
                    foreach (var prop in props)
                    {
                        var p = prop.Split(':');
                        request.Properties.SetString(p[0], p[1]);
                    }

                txt_CorelationId.Text = string.IsNullOrEmpty(txt_CorelationId.Text) ? null : txt_CorelationId.Text;

                //if (request.Properties["WaitForResponse"] == null)
                //    request.Properties.SetBool("WaitForResponse", false);
                //if (request.Properties["RequestId"] == null)
                //    request.Properties.SetString("RequestId", txt_ReqId.Text);

                request.NMSCorrelationID = txt_CorelationId.Text;
                request.NMSPriority = MsgPriority.VeryHigh;

                request.NMSType = txt_NmsType.Text;
                request.NMSTimeToLive = TimeSpan.FromMinutes(Convert.ToDouble(txt_TTL.Text));

                producer.Send(request);

                MessageBox.Show($"message with CorelationId: {txt_CorelationId.Text}, to queue: {txt_writeQ.Text} sent.", "Write success");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "write Failed");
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

        private void btn_ReadFromQ_Click(object sender, EventArgs e)
        {

            Task.Run(() =>
            {
                IConnection connection = null;
                ISession session = null;
                IMessageConsumer consumer = null;
                IDestination consumerDestination = null;
                string msg = "";
                try
                {
                    var connectionFactory = new ConnectionFactory(txt_Uri.Text)
                    {
                        AsyncSend = true,
                        UserName = txt_username.Text,
                        Password = txt_password.Text
                    };
                    connection = connectionFactory.CreateConnection();
                    connection.Start();
                    session = connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
                    consumerDestination = SessionUtil.GetDestination(session, txt_ReadQ.Text);
                    consumer = session.CreateConsumer(consumerDestination);
                    consumer.Listener += delegate (IMessage message)
                    {

                        try
                        {
                            switch (message)
                            {
                                case ITextMessage textMessage:
                                    {


                                        var table = (DataTable)bindingSource.DataSource;
                                        table.Rows.Add(textMessage.NMSCorrelationID, textMessage.Text);
                                        Dgr_Responses.Invoke(new Action(() =>
                                        {
                                            bindingSource.ResetBindings(false);
                                            Dgr_Responses.DataSource = bindingSource.DataSource;
                                            Dgr_Responses.Refresh();

                                        }));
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
                    if (txt_ListenTime.Text != "0")
                        Task.Delay(int.Parse(txt_ListenTime.Text) * 60000).Wait();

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
        private void Read_Click(object sender, EventArgs e)
        {

        }

        private void NewVersion_Load(object sender, EventArgs e)
        {
            Dgr_Responses.DataSource = bindingSource.DataSource;
            Dgr_Responses.Columns[0].Width = 250;
            Dgr_Responses.Columns[1].Width = 530;
        }
    }
}
