using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TaxPayer
{
    internal class Program
    {
        private const string Url = "http://localhost:8800/ExTaxPayer/BankTransactionRequest";
        private const string ApiKey = "11111111-1111-1111-1111-111111111111";
        private const string FilePath = "D:\\Support\\TaxPayer.csv";
        private const int Sleep = 500;
        private const int BatchSize = 10;
        private const string NDate = "1403/04/01";
        private const string DDate = "1403/06/01";
        private static Dictionary<string, string> dictionary;
        private static HttpClient _httpClient;

        private const string FilePathToRead = "D:\\tax\\TaxPayer.csv";
        private const string FilePathToWrite = "D:\\tax\\TaxPayerNew.csv";

        static async Task Main(string[] args)
        {
            //------------------------------
            var readLines = File.ReadAllLines(FilePathToRead);
            var packages = new List<DataWithReference>();
            foreach (var line in readLines)
            {
                var temp = line.Trim().Split(',').ToList();
                var guid = Guid.NewGuid().ToString().Replace("-", string.Empty);
                packages.Add(DataWithReference.Create(temp[0], temp[1], temp[2], temp[3], temp[4], temp[5], guid));
            }

            StringBuilder csvContent = new StringBuilder();
            csvContent.AppendLine("IDENTITY_NUMBER,FULL_NAME,NATIONAL_ID,FROM_DATE,TO_DATE,PERSON_TYPE,REFERENCE_NUMBER,STATE,STATE_TEXT,RS_CODE,IS_SUCCESS,INSERT_DATE,LAST_UPDATE,REQUEST_ID");

            foreach (var item in packages)
            {
                //var rand = new Random();
                //var random = rand.Next(1, 500);
                //var duDate = DateTime.Now.AddDays(-random).ToString("yyyy/dd/MM HH:mm:ss");

                var nowDate = DateTime.Now.ToString("yyyy/dd/MM HH:mm:ss");

                var personType = item.Nid.Length == 10 ? 1 : 2;

                var guid = Guid.NewGuid().ToString().Replace("-", string.Empty);
                csvContent.AppendLine($"{item.Id},{item.Name},'{item.Nid},{item.FDate.Replace("/","")},{item.TDate.Replace("/", "")},{personType},{item.ReferenceNumber},{0},Ready,{1},{1},{nowDate},{nowDate},{guid}");
            }

            File.WriteAllText(FilePathToWrite, csvContent.ToString(),Encoding.UTF8);

            //------------------------------

            var lines = File.ReadAllLines(FilePath);
            var requests = new List<Data>();
            foreach (var line in lines)
            {
                var temp = line.Trim().Split(',').ToList();
                requests.Add(Data.Create(temp[0], temp[1], temp[2], temp[3], temp[4], temp[5]));
            }

            var headers = new Dictionary<string, string> { { "ApiKey", ApiKey } };
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            for (int pageNumber = 0; pageNumber < requests.Count; pageNumber++)
            {
                var items = requests
                 .Skip(BatchSize * pageNumber)
                 .Take(BatchSize).ToList();

                if (items == null || !items.Any())
                    break;

                var req = InputRequest.Create(NDate, DDate, items);
                var body = JsonConvert.SerializeObject(req);
                var res = await SendAsync(headers, body, $"{Guid.NewGuid().ToString().Replace("-", "")}{pageNumber}");
                await Task.Delay(Sleep);
            }
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;
        }

        private static async Task<string> SendAsync(Dictionary<string, string> headers, string body, string rid)
        {
            try
            {
                using (_httpClient = new HttpClient())
                using (var httpRequest = CreateHttpRequest(headers, new Uri(Url)))
                {
                    if (httpRequest.Method != HttpMethod.Get)
                    {
                        var byteArrayContent = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
                        byteArrayContent.Headers.Add("Content-Type", "application/json");
                        byteArrayContent.Headers.Add("RequestGUID", rid);
                        httpRequest.Content = byteArrayContent;
                    }

                    var httpResponse = await _httpClient.SendAsync(httpRequest);
                    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                    Console.WriteLine(responseBody);
                    return responseBody;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }

    public class Data
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string FDate { get; set; }

        public string TDate { get; set; }

        public string Nid { get; set; }

        public string Ptype { get; set; }

        public static Data Create(string id, string name, string nid, string fdate, string tdate, string ptype)
        {
            return new Data
            {
                Id = long.Parse(id),
                Name = name,
                FDate = fdate,
                TDate = tdate,
                Nid = nid,
                Ptype = ptype
            };
        }
    }

    public class DataWithReference
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string FDate { get; set; }

        public string TDate { get; set; }

        public string Nid { get; set; }

        public string Ptype { get; set; }

        public string ReferenceNumber { get; set; }

        public static DataWithReference Create(string id, string name, string nid, string fdate, string tdate, string ptype, string refNumber)
        {
            return new DataWithReference
            {
                Id = long.Parse(id),
                Name = name,
                FDate = fdate,
                TDate = tdate,
                Nid = nid,
                Ptype = ptype,
                ReferenceNumber = refNumber
            };
        }
    }

    public class InputRequest
    {
        [JsonProperty("bs")]
        public long? Bs { get; set; }

        [JsonProperty("nd")]
        public string Nd { get; set; }

        [JsonProperty("dd")]
        public string Dd { get; set; }

        [JsonProperty("data")]
        public List<DataInputRequest> Data { get; set; }

        public static InputRequest Create(string ndate, string dueDate, List<Data> data)
        {
            return new InputRequest
            {
                Bs = data.Count,
                Nd = ndate,
                Dd = dueDate,
                Data = data.Select(DataInputRequest.Create).ToList()
            };
        }
    }

    public class DataInputRequest
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("fr")]
        public string Fr { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("nid")]
        public string Nid { get; set; }

        [JsonProperty("nf")]
        public string Nf { get; set; }

        [JsonProperty("pt")]
        public string Pt { get; set; }

        public static DataInputRequest Create(Data data)
        {
            return new DataInputRequest
            {
                Id = data.Id,
                Fr = data.FDate,
                To = data.TDate,
                Nf = data.Name,
                Nid = data.Nid,
                Pt = data.Ptype
            };
        }
    }
}
