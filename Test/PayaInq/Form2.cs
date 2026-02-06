using InquiryPaya;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace PayaInq
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private string GetCoreStandardShamsiDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(date)}/{getValidDigit(pc.GetMonth(date))}/{getValidDigit(pc.GetDayOfMonth(date))}";

            string getValidDigit(int value) => value < 10 ? $"0{value}" : value.ToSafeJson();
        }

        private async Task<InquiaryFinalTrxStatus.Response> InquiryFromCoreAsync(string transactionId, DateTime fromDate, DateTime toDate, string url, string apiKey)
        {
            try
            {
                HttpClient _httpClient;

                var acceptVersion = "2";
                var body = new InquiaryFinalTrxStatus.Request
                {
                    TransactionId = transactionId,
                    FromDate = GetCoreStandardShamsiDate(fromDate),
                    ToDate = GetCoreStandardShamsiDate(toDate)
                };


                var bodyBytes = Encoding.UTF8.GetBytes(body.ToJson().Trim());
                var uri = new Uri(url);

                var headers = new Dictionary<string, string> {
                { "ApiKey", apiKey },
                { "AcceptVersion", acceptVersion },
            };

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                       SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                //logger.LogInformation($"provided request for sending to core. uri:{url} headers: {headers.ToSafeJson()} body: {body.ToSafeJson()}");

                using (_httpClient = new HttpClient())
                using (var httpRequest = CreateHttpRequest(headers, uri))
                {
                    if (httpRequest.Method != HttpMethod.Get)
                    {
                        var fileContents = bodyBytes;
                        var byteArrayContent = new ByteArrayContent(fileContents);
                        byteArrayContent.Headers.Add("Content-Type", "application/json");
                        httpRequest.Content = byteArrayContent;
                    }

                    var httpResponse = await _httpClient.SendAsync(httpRequest);
                    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                    if (httpResponse.StatusCode != HttpStatusCode.OK)
                        throw new Exception($"Error in getting data from core. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");

                    return responseBody.JsonDeserialize<InquiaryFinalTrxStatus.Response>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(transactionId + "  " + ex.Message);
                return null;
            }
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers?.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;
        }
        private (DateTime, bool) GetDate(string trxId)
        {
            var date = DateTime.Now;
            try
            {
                var con = new SqlConnection(DBConnectionString.Text);
                con.Open();
                string selectquery = @$"select InsertDate from [transaction].transactions where transactionid ='{trxId}'";
                SqlCommand cmd = new SqlCommand(selectquery, con);
                SqlDataReader reader1;
                reader1 = cmd.ExecuteReader();
                if (reader1.Read())
                    date = reader1.GetDateTime(0);
                else
                    throw new Exception("TransactionNotFind");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(trxId + " getDate " + ex.Message);
                return (date, false);

            }
            return (date, true);
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            var trxIds = Transactionidstxt.Text.Split(",", StringSplitOptions.RemoveEmptyEntries);
            var res = "";
            foreach (var item in trxIds)
            {
                var query = "";
                var date = GetDate(item);
                if (!date.Item2)
                    continue;

                var response = await InquiryFromCoreAsync(item, date.Item1.AddHours(-1), date.Item1.AddHours(6), serviceUrl.Text, ApiKey.Text);
                if (response != null && response.IsSuccess && response.ResultData != null && response.ResultData.Result != null)
                {
                    if (response.ResultData.Result.PayaResult != null)
                    {

                        var paya = response.ResultData.Result.PayaResult;

                        var responseBody = new
                        {
                            IsSuccess = true,
                            Message = "عمليات با موفقيت انجام شد",
                            RsCode = 1,
                            Amount = paya.Amount,
                            RecieverFullNam = paya.AccountName,
                            DestinationIban = paya.DestinationIban,
                            Description = paya.SourceComment,
                            TransactionDate = date.Item1.ToString("yyyy/MM/dd HH:mm:ss"),
                            TransactionId = item,
                            EndToEndId = paya.RefrenceNumber,
                            TransactionCode = paya.TransactionNumber
                        };

                        query = @$"update [transaction].Transactions set ResponseBody = '{responseBody.ToJson()}'
                            where transactionid = '{item}' ";

                    }
                    else if (response.ResultData.Result.SatnaResult != null)
                    {

                        var satna = response.ResultData.Result.SatnaResult;


                        var responseBody = new
                        {
                            IsSuccess = true,
                            Message = "عمليات با موفقيت انجام شد",
                            RsCode = 1,
                            Amount = satna.Amount,
                            RecieverLastName = satna.RecieverLastName,
                            DestinationDepNum = satna.RecieverDepositNumber,
                            UserReferenceNumber = satna.UserReferenceNumber,
                            TransactionDate = date.Item1.ToString("yyyy/MM/dd HH:mm:ss"),
                            TransactionId = item,
                            TransactionCode = satna.TransactionNumber
                        };

                        query = @$"update [transaction].Transactions set ResponseBody = '{responseBody.ToJson()}'
                            where transactionid = '{item}' ";
                    }
                    else query = "--NotFound";


                }
                else query = "--NotFound2";


                res += query + "\n";
            }

            ResultTxt.Text = res;
        }
    }
}
