using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.Util;
using Newtonsoft.Json;

namespace PodActiveMQ
{
    static class Program
    {
        static async Task Main(string[] args)
        {
            #region Request

            var reqStep5 = new RequestFifthWrapper
            {
                content = "تست",
                mobileNumbers = new List<string>
                {
                    "09151242904"
                }
            };

            var reqStep4 = new RequestFourthWrapper
            {
                content = reqStep5,
                smsTypeId = 0
            }.ToSafeJson();

            var reqStep3 = new RequestThirdWrapper
            {
                body = reqStep4,
                headers = new RequestHeaders { apiToken = new List<string> { "6593fb9bbea74511b4367c3a9418eb13" } },
                method = "POST",
                uri = "/service/sms/"
            }.ToSafeJson();

            var reqStep2 = new RequestSecondWrapper
            {
                content = reqStep3,
                peerName = "notif1",
                ttl = 600000
            }.ToSafeJson();

            var reqStep1 = new RequestFirstWrapper
            {
                content = reqStep2,
                type = 3
            }.ToSafeJson();

            #endregion

            #region Response

            var resStep3 = new ResponseThirdWrapper
            {
                hasError = false,
                errorDescription = null,
                errorCode = 0,
                content = new Content { messageId = "6900ab0fe3aa-4d4e-b4fc-b0f360e34b91", description = "ارسال با موفقیت انجام شد." },
                totalCount = 0,
                lastUpdated = null,
                price = 285.0
            }.ToSafeJson();

            var resStep2 = new ResponseSecondWrapper
            {
                headers = new ResponseHeaders { price = new List<string> { "285.0" } },
                body = resStep3,
                statusCode = 200
            }.ToSafeJson();

            var resStep1 = new ResponseFirsWrapper
            {
                id = 276628566,
                senderId = 4831287,
                content = resStep2,
                type = 3
            }.ToSafeJson();

            #endregion

            var ConnectionFactory= new ConnectionFactory("tcp://10.56.16.25:61616")
            {
                AsyncSend = true,
                UserName = "admin",
                Password = "admin",DispatchAsync = false
            };
            var connection = ConnectionFactory.CreateConnection();
            connection.Start();
            var session = connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
            var producerDestination = SessionUtil.GetDestination(session, "PasargadOut");
            var producer = session.CreateProducer(producerDestination);

            var request = session.CreateBytesMessage(Encoding.UTF8.GetBytes(resStep1));
            request.NMSTimeToLive=TimeSpan.MaxValue;
            producer.Send(request);
            connection.Close();

            Debug.WriteLine($"Req:\n{reqStep1}");
            Debug.WriteLine($"Res:\n{resStep1}");
            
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

}
