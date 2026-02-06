using Newtonsoft.Json.Linq;
using RestSharp;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WSDLTest
{
    public partial class Form3 : Form
    {

        public Form3()
        {
            InitializeComponent();

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }


        private void Login_Btn_Click(object sender, EventArgs e)
        {
            string userName = "dotin_ucp";// "USER1";
            string pwd = "QCf5DX0EVSs6B4";//"112233";
            string token = string.Empty;

           
            try
            {
                var service = new MCIService.Service();
                token = service.GetToken();
                service.AuthHeaderValue = new MCIService.AuthHeader();
                service.AuthHeaderValue.UserName = userName;
                service.AuthHeaderValue.Password = GetPassword(userName, pwd, token);
                //service.Url = "http://localhost:12000/MCI/GetToken";
                //var result = service.InsertVirtualVosoli("11", "990105", "123151", "151321", "1", "123", "3", "990105");

                var result = service.InsertVirtualVosoli("11", "990105", "4116452230154", "5683171", "1", "123", "3", "990105");

                Console.WriteLine(result);
                Console.ReadLine();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public static string GetPassword(string UserName, string Pwd, string Token)
        {
            return Hash(UserName.ToUpper() + "|" + Pwd + "|" + Token);
        }

        private static string Hash(string ToHash)
        {
            // First we need to convert the string into bytes, which means  using a text encoder.
            Encoder enc = System.Text.Encoding.ASCII.GetEncoder();
            // Create a buffer large enough to hold the string
            byte[] data = new byte[ToHash.Length];
            enc.GetBytes(ToHash.ToCharArray(), 0, ToHash.Length, data, 0, true);
            // This is one implementation of the abstract class MD5.
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = md5.ComputeHash(data);
            return BitConverter.ToString(result).Replace("-", "").ToLower();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
 
            try
            {
                var service = new News.Service();
                string request = $@"<request version=""1.0"">
                                    <userid>5</userid>
                                    <password>Gyio4328^abhcg</password>
                                    <action>SearchNews</action>
                                    <body></body>
                                    </request>";

                var result = service.XmsRequest(request);
                MessageBox.Show(result);
                //Console.WriteLine(result);
                //Console.ReadLine();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string jsonStr = $@"{{   
                                ""NationalCode"": ""2571714181"",
                                ""CardHolderMobileNo"": ""09128695120"",
                                ""SourceCardNumber"": ""5022291000000487"",
                                ""ClientUserAgent"": ""1"",
                                ""DestinationCardNumber"": ""5022291036382050""
                                }}";
            //var json = new JavaScriptSerializer();
            //var data = json.Deserialize<Dictionary<string, Dictionary<string, string>>[]>(jsonStr);
            //var objects = JArray.Parse(jsonStr);
            JObject o = JObject.Parse(jsonStr);
            var parsed = JObject.Parse(jsonStr);
            var cardNumber = string.Empty;
            var value = JObject.Parse(jsonStr).GetValue("SourceCardNumber");
            var property = JObject.Parse(jsonStr).Properties().SingleOrDefault(x => x.Name == "CardNumber" || x.Name == "SourceCardNumber");
            if (property != null)
                cardNumber = property.Value.ToString();

        }

        private void button3_Click(object sender1, EventArgs e)
        {
            //Method0
            var client = new RestClient("https://10.100.1.227:8443/OAuth-server/OAuth/token");
            var request0 = new RestRequest(Method.POST);
            request0.AddHeader("content-type", "application/x-www-form-urlencoded");
            request0.AddParameter("application/x-www-form-urlencoded", "grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user", ParameterType.RequestBody); //&scope = null//&scope=YOUR_SCOPES

            ServicePointManager.ServerCertificateValidationCallback +=
               (sender, certificate, chain, sslPolicyErrors) => true;

            IRestResponse response0 = client.Execute(request0);

            //Method1
            string url = "https://10.20.12.57:8443/OAuth-server/OAuth/token?grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user&redirect_uri=https://news.google.com/";
            WebRequest request = WebRequest.Create(
              url);
            request.Method = "Post";
            // If required by the server, set the credentials.
            request.Credentials = CredentialCache.DefaultCredentials;
            ServicePointManager.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => true;

            // Get the response.
            WebResponse response = request.GetResponse();
            // Display the status.
            Console.WriteLine(((HttpWebResponse)response).StatusDescription);
            // Get the stream containing content returned by the server.
            Stream dataStream = response.GetResponseStream();
            // Open the stream using a StreamReader for easy access.
            StreamReader reader = new StreamReader(dataStream);
            // Read the content.
            string responseFromServer = reader.ReadToEnd();
            // Display the content.
            Console.WriteLine(responseFromServer);
            // Clean up the streams and the response.
            reader.Close();
            response.Close();


            //Method2
            string url1 = "https://10.20.12.57:8443/OAuth-server/OAuth/token?grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user&redirect_uri=https://news.google.com/";
            HttpWebRequest request1 = (HttpWebRequest)HttpWebRequest.Create(url1);
            request1.Method = "Post";
            ServicePointManager.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => true;

            using (HttpWebResponse response1 = (HttpWebResponse)request1.GetResponse())
            {
                var urlParameters = HttpUtility.ParseQueryString(response1.ResponseUri.Query);
                // extract the access token from the url.

                string accessToken = urlParameters["access_token"];
            }

            //Method3
            var url3 = "http://10.20.12.57:3000/clients/delegate-registration";
            var accessToken1 = "e77ae67a-8285-4fc9-9fb9-4a9ff607bc3b";
            var webBrowser = new WebBrowser();
            webBrowser.Dock = DockStyle.Fill;
            //webBrowser.GoHome();

            //webBrowser.Navigate(url2); //(url.SettingsValue, "_blank", post, headers);
            webBrowser.Navigate(url3, true);

            //Metod 4
            string url2 = "https://10.20.12.57:8443/OAuth-server/OAuth/token?grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user&redirect_uri=https://news.google.com/";
            ServicePointManager.ServerCertificateValidationCallback +=
                    (sender, certificate, chain, sslPolicyErrors) => true;
            var responseFromServer1 = MakeDirectServiceCall(string.Empty, url2);

            //var model = result.JsonDeserialize<Response>();
            var result = string.Empty;
            var property = JObject.Parse(responseFromServer1).Properties().SingleOrDefault(x => x.Name == "access_token");
            if (property != null)
                result = property.Value.ToString();


        }


        public string MakeDirectServiceCall(string endPointRequestBody, string requestUrl)
        {
            List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", endPointRequestBody) };

            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = new Uri(requestUrl)
            };

            var content = new FormUrlEncodedContent(postData);
            content = null;
            httpRequest.Content = content;
            var httpClient = new HttpClient();
            var httpResponse = httpClient.SendAsync(httpRequest).Result;
            var endPointResponse = (httpResponse.Content?.ReadAsStringAsync()).Result;
            return endPointResponse;
        }

        private void button4_Click(object sender2, EventArgs e)
        {
            //request0.AddHeader("content-type", "application/x-www-form-urlencoded");
            //request0.AddParameter("application/x-www-form-urlencoded", "grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user", ParameterType.RequestBody); //&scope = null//&scope=YOUR_SCOPES

            var client = new RestClient("https://10.100.1.227:8443/OAuth-server/scopes-management/scopes");
            var request = new RestRequest(Method.POST);
            //request.AddHeader("postman-token", "59873a22-b325-4d3e-8c83-d93e0f32698a");
            request.AddHeader("cache-control", "no-cache");
            request.AddHeader("authorization", "Bearer 59873a22-b325-4d3e-8c83-d93e0f32698a");
            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddParameter("application/x-www-form-urlencoded", "value=test5&restricted=FALSE&description=test5", ParameterType.RequestBody);
            //request.AddParameter("application/x-www-form-urlencoded", "grant_type=client_credentials&client_id=oAuthTestClient&client_secret=secret&scope=user", ParameterType.RequestBody); //&scope = null//&scope=YOUR_SCOPES

            ServicePointManager.ServerCertificateValidationCallback +=
                  (sender, certificate, chain, sslPolicyErrors) => true;

            IRestResponse response = client.Execute(request);
        }

        //public async Task<string> MakeDirectCoreServiceCall(string endPointRequestBody, string requestUrl)
        //{
        //    List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", endPointRequestBody) };

        //    HttpRequestMessage httpRequest = new HttpRequestMessage
        //    {
        //        Method = new HttpMethod("POST"),
        //        RequestUri = new Uri(requestUrl)
        //    };

        //    var content = new FormUrlEncodedContent(postData);
        //    httpRequest.Content = content;
        //    var httpClient = new HttpClient();
        //    var httpResponse = await httpClient.SendAsync(httpRequest);
        //    var endPointResponse = await httpResponse.Content?.ReadAsStringAsync();
        //    return endPointResponse;
        //}

    }
}
