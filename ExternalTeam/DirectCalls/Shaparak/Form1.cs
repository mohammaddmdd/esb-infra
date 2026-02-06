using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Shaparak
{
    public partial class Form1 : Form
    {
        int timer = 120;
        private RequestManager _requestManager;
        string log = string.Empty;
        public Form1()
        {
           

            InitializeComponent();
            System.Windows.Forms.Application.DoEvents();
            this.txt_BodyOtp.Text = Properties.Settings.Default.txt_BodyOtp;
            this.txt_Headers.Text = Properties.Settings.Default.txt_Headers;
            this.txt_Shaparak.Text = Properties.Settings.Default.txt_Shaparak;
            this.txt_BodyCardInfo.Text = Properties.Settings.Default.txt_BodyCardInfo;
            this.txt_PkShaparak.Text = Properties.Settings.Default.txt_PkShaparak;
            this.txt_esb.Text = Properties.Settings.Default.txt_esb;
            lbl_timer.Text = timer.ToString();
            timer1.Interval = 1000;
            timer1.Enabled = false;
            _requestManager = new RequestManager();
        }

        private async void button1_Click(object sender, EventArgs e)
        {

           
            timer = 120;
            timer1.Enabled = true;
            System.Windows.Forms.Application.DoEvents();
            timer1.Start();
            log=string.Empty;
            btn_Send.Text = "Sending...";
            btn_Send.BackColor = Color.Chartreuse;
            btn_Send.Enabled = false;
            
            bool newCon = Convert.ToBoolean(txt_connectionType.Text);
            var aaa = txt_BodyOtp.Text;
            await Task.Run(() =>
            {
                var listOtpInput = JsonConvert.DeserializeObject<List<OtpInput>>(txt_BodyOtp.Text);
                var cardInfoInput = JsonConvert.DeserializeObject<CardInfoInput>(txt_BodyCardInfo.Text);
                var headers = JsonConvert.DeserializeObject<Dictionary<string, string>>(txt_Headers.Text);

                if (listOtpInput.Count() == 0)
                    MessageBox.Show("Fill Data!!");

                int count = 0;
                foreach (var otpInput in listOtpInput)
                {
                    var client1 = _requestManager.CreateClient();
                    var client2 = _requestManager.CreateClient();
                    var client3 = _requestManager.CreateClient();
                    
                    log += Environment.NewLine + Environment.NewLine + $"-------------------------------------------- {count++} ----{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}--------------------------------------" + Environment.NewLine;

                    try
                    {
                        var cardInfoRes1 = GetCardInfo(cardInfoInput, otpInput, headers, client1);

                        GetCardInfoEsb(new Uri("http://localhost:8800/hub/CardHolderInquirySync"),"{test/kashfi/}", headers, "11111111-1111-1111-1111-111111111111", string.Empty, client1);

                        GetOtp(cardInfoInput, otpInput, cardInfoRes1, headers, client2);

                        var cardInfoRes2 = GetCardInfo(cardInfoInput, otpInput, headers, client3);

                        GetOtp(cardInfoInput, otpInput, cardInfoRes2, headers, client2);

                    }
                    catch (Exception ex)
                    {
                        log += $"------- {otpInput.CardId} -- error {ex.GetExceptionDetails()}" + Environment.NewLine;
                    }
                }
            });

            txt_res.Text = log;
            btn_Send.Text = "send";
            btn_Send.BackColor = default;
            btn_Send.Enabled = true;
        }

        private ResponseCardInfo GetCardInfo(CardInfoInput cardInfoInput, OtpInput otpInput, Dictionary<string, string> headers, HttpClient client)
        {
            var outputCardInfo = JsonConvert.SerializeObject(CardInfoOutput.Create(cardInfoInput, otpInput));

            log += $"------- {otpInput.CardId} CardInfoReq:{outputCardInfo}" + Environment.NewLine;

            var bodyBytes = outputCardInfo.ConvertToBytes();
            var cardInfoRes = _requestManager.SendHttpReqByClient(new Uri(txt_esb.Text), bodyBytes, headers, client);

            log += $"------- {otpInput.CardId} CardInfoRes:{cardInfoRes}" + Environment.NewLine;

            var resCardInfo = JsonConvert.DeserializeObject<ResponseCardInfo>(cardInfoRes.responseBody);

            if (resCardInfo != null && resCardInfo.Status == 1)
            {
                log += $"------- {otpInput.CardId} CardInfo Success" + Environment.NewLine;
            }
            else
                throw new Exception($"FailedCardInfo");

            return resCardInfo;
        }

        private void GetOtp(CardInfoInput cardInfoInput, OtpInput otpInput, ResponseCardInfo responseCardInfo, Dictionary<string, string> headers, HttpClient client)
        {
            var reqOtp = OtpOutput.Create(otpInput, responseCardInfo.ApprovalCode, 1);
            var securityFactor = GenerateSecurityFactor(reqOtp, HttpUtility.HtmlDecode(txt_PkShaparak.Text));
            reqOtp.SecurityFactor = securityFactor;

            var outputOtp = JsonConvert.SerializeObject(reqOtp);

            log += $"------- {otpInput.CardId} OtpReq:{outputOtp}" + Environment.NewLine;

            var bodyBytes = outputOtp.ConvertToBytes();

            var otpRes = _requestManager.SendHttpReqByClient(new Uri(txt_Shaparak.Text), bodyBytes, headers, client);

            log += $"------- {otpInput.CardId} OtpRes: {otpRes}" + Environment.NewLine;

            var otpResObj = JsonConvert.DeserializeObject<ResponseOtp>(otpRes.responseBody);

            if (otpResObj != null && otpResObj.Status == 1)
                log += $"------- {otpInput.CardId} OtpRes Success" + Environment.NewLine;
            else
                throw new Exception($"FailedOtp");            
        }

        private static byte[] HashAndSignBytes(byte[] dataToSign, RSAParameters key)
        {
            try
            {
                // Create a new instance of RSACryptoServiceProvider using the  
                // key from RSAParameters.  
                var rsAalg = new RSACryptoServiceProvider();

                rsAalg.ImportParameters(key);

                // Hash and sign the data. Pass a new instance of SHA1CryptoServiceProvider 
                // to specify the use of SHA1 for hashing. 
                return rsAalg.SignData(dataToSign, new SHA1CryptoServiceProvider());
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.Message);

                return null;
            }
        }

        private string GenerateSecurityFactor(OtpOutput otpOutput, string privateKey)
        {
            if (otpOutput is null) return null;
            var rrn = !string.IsNullOrWhiteSpace(otpOutput.Rrn) ? otpOutput.Rrn : "null";
            var stan = otpOutput.Stan != null ? otpOutput.Stan.ToString() : "null";

            var dataToSign = $"{otpOutput.TrackingNumber}|{otpOutput.SourcePAN}|{otpOutput.DestinationPAN}|{otpOutput.Amount}|{otpOutput.TransactionType}|{otpOutput.AcceptorCode}|{otpOutput.TerminalNumber}|{otpOutput.TerminalType}|{otpOutput.AccessAddress}|{rrn}|{stan}|";
            string signedData = SignData(dataToSign, privateKey);
            return signedData;
        }

        private string SignData(string dataToSign, string privateKey)
        {
            try
            {
                var dataBytes = dataToSign.ConvertToBytes();
                var signData = SignHelper.SignSha256(dataBytes, privateKey);
                if (signData == null)
                    throw new Exception("Invalid signedData");

                return Convert.ToBase64String(signData);
            }
            catch (Exception ex)
            {
            }
            return null;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timer > 0)
                lbl_timer.Text = TimeSpan.FromSeconds(timer--).ToString();
            else
                timer1.Stop();
        }

        private (HttpResponseMessage httpResponse, string responseBody) GetCardInfoEsb(Uri uri, string body, Dictionary<string, string> headers, string apiKey, string pkEsb,HttpClient client)
        {
            var bodyBytes = body.ConvertToBytes();
            if (!string.IsNullOrEmpty(pkEsb))
            {
                var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
                var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{apiKey}#").Concat(bodyBytes).ToArray();

                using var rsa = new RSACryptoServiceProvider();
                rsa.FromXmlString(pkEsb);
                var rsaParams = rsa.ExportParameters(true);
                var signedData = HashAndSignBytes(dataToSign, rsaParams);

                var strSignedData = Convert.ToBase64String(signedData);

                HeadersHelper.AddHeader(headers, "Signature", strSignedData);
            }

            var cardInfoRes = _requestManager.SendHttpReqByClient(uri, bodyBytes, headers, client);
            return cardInfoRes;
        }
    }
}
