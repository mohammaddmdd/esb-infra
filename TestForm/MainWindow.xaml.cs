using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TestForm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }




        private async void Button_Click(object sender, RoutedEventArgs e)
        {


            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<TaskAndItemMapperNew> tasks = new List<TaskAndItemMapperNew>();
                long sum = 0; 
                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {

                    var splited = item.Split(',');
                    string documentItemExtraInfo1 = $@"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{}}}}#{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{}}}}";
                    string documentExtraInfo = $@"{{'type':'','scope':'','token':null,'userMetaData':[],'systemMetaData':{{}}}}";
;                  

                    var requestContent = $@"<list>
                            <usecases username=""{Username.Text}"" password=""{CorePassword.Text}"" ip=""{CoreIP.Text}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{CoreBranchCode.Text}"">
                            <usecase name=""special-issue-document"" subsystem=""deposit"" pattern=""special-issue-document.txt"" transactionId=""{splited[2]}"">
                            <request no=""1"">
                            <parameter key=""comment"" value=""بند اصلاحیه،بازگشت پول  جهت واریز اشتباه تراکنش شاپرکی"" type=""constant""/>
                            <parameter key=""documentExtraInfo"" value=""{documentExtraInfo}"" type=""constant""/>
                            <parameter key=""branchCode"" value=""995"" type=""constant""/>
                            <parameter key=""transferMoneyBillNumber"" value=""*"" type=""constant""/>
                            <parameter key=""itemTransferMoneyBillNumber"" value=""#"" type=""constant""/>
                            <parameter key=""item"" value=""DEPOSIT,{splited[0]},True,{splited[1]}#ACCOUNT,1-998-42183-IRR-1,False,{splited[1]}"" type=""constant""/>
                            <parameter key=""itemComment"" value=""بند اصلاحیه،بازگشت پول  جهت واریز اشتباه تراکنش شاپرکی#بند اصلاحیه،بازگشت پول  جهت واریز اشتباه تراکنش شاپرکی"" type=""constant""/>
                            <parameter key=""documentItemExtraInfo"" value=""{documentItemExtraInfo1}"" type=""constant""/>
                            <parameter key=""isoCode"" value=""select c.swiftInfo.isoCode from Currency c where c.swiftInfo.swiftCode='IRR'"" type=""query""/>
                            </request>
                            </usecase>
                            </usecases>
                            </list>";

                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        //using (var httpClient = new HttpClient())
                        //{
                        //    var content = new FormUrlEncodedContent(postData);
                        //    httpRequest.Content = content;

                        //    var httpResponse = await httpClient.SendAsync(httpRequest);
                        //    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                        //    responses.Add("-------------------");
                        //    responses.Add("Item: " + item.Trim() + " Response: " + responseBody);
                        //    File.WriteAllLines(OutPutFileAddress.Text, responses);
                        //}

                        var result = await SendReq(requestContent);
                       
                        if (!string.IsNullOrEmpty(result) && result.Contains("<rsCode>DE_01"))
                            sum += Convert.ToInt64(splited[1]);



                        responses.Add("Item: " + item.Trim() + ", TransactionId:" + splited[2] + ", Response:" + requestContent + ", Response: " + result + ", Sum:"+ sum.ToString());
                        responses.Add("-------------------");
                        File.AppendAllLines(OutPutFileAddress.Text, responses);
                    }
                    else
                    {
                        tasks.Add(new TaskAndItemMapperNew()
                        {
                            Item = item,
                            Task = SendReq(requestContent),
                            Content =requestContent, 
                            TransactionId = splited[2], 
                            Amount = splited[1]
                        });

                        var currentIndex = fileData.ToList().FindIndex(i => i == item) + 1;
                        var minus = fileData.Length - currentIndex;
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count || (minus < Convert.ToInt32(ThreadCount.Text) && fileData.Length == currentIndex))
                        {
                            var taskList = tasks.Select(t => t.Task).ToList();
                            await Task.WhenAll(taskList);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                
                                var result = await taskList[i];

                                if (!string.IsNullOrEmpty(result) && result.Contains("<rsCode>DE_01"))
                                    sum += Convert.ToInt64(tasks[i].Amount); 


                                responses.Add("Item: " + tasks[i].Item + "TransactionId:"+ tasks[i].TransactionId+ ", Content:" + tasks[i].Content + ", Response: " + result + ", sum" + sum );
                                responses.Add("-------------------");
                            }
                            tasks = new List<TaskAndItemMapperNew>();
                            File.AppendAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");
            //var responses = new List<string>();

            //try
            //{
            //    var fileData = File.ReadAllLines(FileAddress.Text);
            //    foreach (var item in fileData)
            //    {

            //        //string req = $@"{{""TokenId"":""{item.Trim()}"" }}";


            //        //var httpRequest = new HttpRequestMessage
            //        //{
            //        //    Method = new HttpMethod("POST"),
            //        //    RequestUri = new Uri(CoreUrl.Text),
            //        //};
            //        //using (var httpClient = new HttpClient())
            //        //{
            //        //    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //        //    httpRequest.Headers.Clear();
            //        //    //httpRequest.Headers.Add("Content-Type", "application/json");
            //        //    httpRequest.Headers.Add("ApiKey", ApiKey.Text);


            //        //    var content = new StringContent(req, Encoding.UTF8, "application/json");

            //        //    httpRequest.Content = content;

            //        //    var httpResponse = httpClient.SendAsync(httpRequest).Result;
            //        //    var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
            //        //    responses.Add("----------------------");
            //        //    responses.Add("TokenId: " + item.Trim() + " " + responseBody);
            //        //}
            //    }
            //}
            //catch (Exception ex)
            //{
            //    responses.Add(ex.Message);
            //}

            //File.WriteAllLines(OutPutFileAddress.Text, responses);
            //MessageBox.Show("OperationCompeleted");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {
                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                    string revParam;
                    if (RevBySerial.IsChecked.Value)
                        revParam = $@"<parameter key=""transferMoneyBill"" value=""{item.Trim()}"" type=""constant""/>";
                    else
                        revParam = $@"<parameter key=""transactionNumber"" value=""{item.Trim()}"" type=""constant""/>";

                    var requestContent = $@"<list>
                        <usecases username=""{Username.Text}"" password=""{CorePassword.Text}"" ip=""{CoreIP.Text}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{CoreBranchCode.Text}"">
                            <usecase subsystem=""deposit"" pattern=""cancel-deposit-transactions.txt"" name=""cancel-deposit-transactions"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                                {revParam}
                                </request>
                            </usecase>
                        </usecases>
                    </list>";


                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    using (var httpClient = new HttpClient())
                    {
                        var content = new FormUrlEncodedContent(postData);
                        httpRequest.Content = content;

                        var httpResponse = httpClient.SendAsync(httpRequest).Result;
                        var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
                        responses.Add("-------------------");
                        responses.Add("Item: " + item.Trim() + " " + responseBody);
                    }
                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
            }

            File.WriteAllLines(OutPutFileAddress.Text, responses);
            MessageBox.Show("OperationCompeleted");

        }

        private async void VerifyButton_Click(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<Task<string>> tasks = new List<Task<string>>();

                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                    var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                            <list version=""2"">
                                                <usecases username=""{Username.Text}"" password=""{CorePassword.Text}"" ip=""{CoreIP.Text}"" currentBranch=""{CoreBranchCode.Text}"">
                                                     <usecase name=""confirm-ct-request"">
                                                        <parameter key=""endToEndId"" value=""{item}"" type=""constant""/>
                                                    </usecase>
                                                </usecases>
                                            </list>";


                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        using (var httpClient = new HttpClient())
                        {
                            var content = new FormUrlEncodedContent(postData);
                            httpRequest.Content = content;

                            var httpResponse = await httpClient.SendAsync(httpRequest);
                            var responseBody = await httpResponse.Content.ReadAsStringAsync();
                            responses.Add("-------------------");
                            responses.Add("Item: " + item.Trim() + " " + responseBody);
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                        }
                    }
                    else
                    {
                        tasks.Add(SendReq(requestContent));
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count)
                        {
                            await Task.WhenAll(tasks);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                responses.Add("-------------------");
                                responses.Add("Item: " + item + " " + (await tasks[i]).Trim());
                            }
                            tasks = new List<Task<string>>();
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");
        }

        private async void VerifySatnaButton_Click(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<Task<string>> tasks = new List<Task<string>>();

                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                    var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                        <list>
                                           <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{CoreIP.Text}"" currentBranch=""{CoreBranchCode.Text}"" password=""{CorePassword.Text}"" username=""{Username.Text}"">
                                            <usecase pattern=""approve-in-branch.txt"" subsystem=""satna"" name=""approve-in-branch"">
                                                <request no=""1"">
                                                <parameter key=""userReferenceNumber"" value=""=""{item}"" type=""constant""/>
                                                </request>
                                                <request no=""2""/>
                                            </usecase>
                                           </usecases>
                                        </list>";





                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        using (var httpClient = new HttpClient())
                        {
                            var content = new FormUrlEncodedContent(postData);
                            httpRequest.Content = content;

                            var httpResponse = await httpClient.SendAsync(httpRequest);
                            var responseBody = await httpResponse.Content.ReadAsStringAsync();
                            responses.Add("-------------------");
                            responses.Add("Item: " + item.Trim() + " " + responseBody);
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                        }
                    }
                    else
                    {
                        tasks.Add(SendReq(requestContent));
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count)
                        {
                            await Task.WhenAll(tasks);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                responses.Add("-------------------");
                                responses.Add("Item: " + item + " " + (await tasks[i]).Trim());
                            }
                            tasks = new List<Task<string>>();
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");
        }


        private async void IssueDocButton_Click(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<TaskAndItemMapper> tasks = new List<TaskAndItemMapper>();

                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                    var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                           <usecases ip=""{CoreIP.Text}"" currentBranch=""{CoreBranchCode.Text}"" password=""{CorePassword.Text}"" username=""{Username.Text}"">
                                            <usecase name=""service-transaction-inquiry"">
                                                <parameter key=""transactionId"" value=""{item}""/>
                                            </usecase>
                                           </usecases>
                                        </list>";

                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        //using (var httpClient = new HttpClient())
                        //{
                        //    var content = new FormUrlEncodedContent(postData);
                        //    httpRequest.Content = content;

                        //    var httpResponse = await httpClient.SendAsync(httpRequest);
                        //    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                        //    responses.Add("-------------------");
                        //    responses.Add("Item: " + item.Trim() + " Response: " + responseBody);
                        //    File.WriteAllLines(OutPutFileAddress.Text, responses);
                        //}

                        var result = await SendReq(requestContent);
                        responses.Add("-------------------");
                        responses.Add("Item: " + item.Trim() + " Response: " + result);
                        File.AppendAllLines(OutPutFileAddress.Text, responses);
                    }
                    else
                    {


                        tasks.Add(new TaskAndItemMapper()
                        {
                            Item = item,
                            Task = SendReq(requestContent)
                        });

                        var currentIndex = fileData.ToList().FindIndex(i => i == item) + 1;
                        var minus = fileData.Length - currentIndex;
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count || (minus < Convert.ToInt32(ThreadCount.Text) && fileData.Length == currentIndex))
                        {
                            var taskList = tasks.Select(t => t.Task).ToList();
                            await Task.WhenAll(taskList);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                responses.Add("-------------------");
                                responses.Add("Item: " + tasks[i].Item + " Response: " + (await taskList[i]).Trim());
                            }
                            tasks = new List<TaskAndItemMapper>();
                            File.AppendAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");
        }


        public class TaskAndItemMapper
        {
            public string Item { get; set; }
            public Task<string> Task { get; set; }
        }
        public class TaskAndItemMapperNew
        {
            public string Item { get; set; }
            public Task<string> Task { get; set; }
            public string Content { get; set; }
            public string TransactionId { get; set; }
            public string Amount { get; set; }
        }
        private async void PayaReverseButton_Click(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<Task<string>> tasks = new List<Task<string>>();

                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                    var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                           <usecases ip=""{CoreIP.Text}"" currentBranch=""{CoreBranchCode.Text}"" password=""{CorePassword.Text}"" username=""{Username.Text}"">
                                            <usecase name=""reverse-ct-request"">
                                                <parameter key=""transactionId"" value=""{item}""/>
                                            </usecase>
                                           </usecases>
                                        </list>";

                    var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

                    HttpRequestMessage httpRequest = new HttpRequestMessage
                    {
                        Method = new HttpMethod("POST"),
                        RequestUri = new Uri(CoreUrl.Text)
                    };
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        using (var httpClient = new HttpClient())
                        {
                            var content = new FormUrlEncodedContent(postData);
                            httpRequest.Content = content;

                            var httpResponse = await httpClient.SendAsync(httpRequest);
                            var responseBody = await httpResponse.Content.ReadAsStringAsync();
                            responses.Add("-------------------");
                            responses.Add("Item: " + item.Trim() + " Response: " + responseBody);
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                        }
                    }
                    else
                    {
                        tasks.Add(SendReq(requestContent));
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count)
                        {
                            await Task.WhenAll(tasks);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                responses.Add("-------------------");
                                responses.Add("Item: " + item + " Response: " + (await tasks[i]).Trim());
                            }
                            tasks = new List<Task<string>>();
                            File.WriteAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");
        }


        private async Task<string> SendReq(string requestContent)
        {
            var postData = new List<KeyValuePair<string, string>>
                        {new KeyValuePair<string, string>("usecaseXML", requestContent)};

            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = new Uri(CoreUrl.Text)
            };
            string responseBody;
            using (var httpClient = new HttpClient())
            {
                var content = new FormUrlEncodedContent(postData);
                httpRequest.Content = content;

                var httpResponse = await httpClient.SendAsync(httpRequest);
                responseBody = await httpResponse.Content.ReadAsStringAsync();

            }

            return responseBody;
        }

        
        
        private async void PodIssueDocButton_Click(object sender, RoutedEventArgs e)
        {
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            var responses = new List<string>();

            try
            {

                List<TaskAndItemMapper> tasks = new List<TaskAndItemMapper>();

                var fileData = File.ReadAllLines(FileAddress.Text);
                foreach (var item in fileData)
                {
                   

                 

                    //HttpRequestMessage httpRequest = new HttpRequestMessage
                    //{
                    //    Method = new HttpMethod("GET"),
                    //    RequestUri = new Uri(CoreUrl.Text+$"&uniqueId={item}") , 
                        
                    //};
                    //httpRequest.Headers.Add("_token_", ""); 
                    //httpRequest.Headers.Add("_token_issuer_", "1");
                    if (string.IsNullOrEmpty(ThreadCount.Text) || ThreadCount.Text == "1")
                    {


                        //using (var httpClient = new HttpClient())
                        //{
                        //    var content = new FormUrlEncodedContent(postData);
                        //    httpRequest.Content = content;

                        //    var httpResponse = await httpClient.SendAsync(httpRequest);
                        //    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                        //    responses.Add("-------------------");
                        //    responses.Add("Item: " + item.Trim() + " Response: " + responseBody);
                        //    File.WriteAllLines(OutPutFileAddress.Text, responses);
                        //}

                        var result = await SendPodReq(item);
                        responses.Add("-------------------");
                        responses.Add("Item: " + item.Trim() + " Response: " + result);
                        File.AppendAllLines(OutPutFileAddress.Text, responses);
                    }
                    else
                    {


                        tasks.Add(new TaskAndItemMapper()
                        {
                            Item = item,
                            Task = SendPodReq(item)
                        });

                        var currentIndex = fileData.ToList().FindIndex(i => i == item) + 1;
                        var minus = fileData.Length - currentIndex;
                        if (Convert.ToInt32(ThreadCount.Text) == tasks.Count || (minus < Convert.ToInt32(ThreadCount.Text) && fileData.Length == currentIndex))
                        {
                            var taskList = tasks.Select(t => t.Task).ToList();
                            await Task.WhenAll(taskList);
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                responses.Add("-------------------");
                                responses.Add("Item: " + tasks[i].Item + " Response: " + (await taskList[i]).Trim());
                            }
                            tasks = new List<TaskAndItemMapper>();
                            File.AppendAllLines(OutPutFileAddress.Text, responses);
                            responses = new List<string>();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                responses.Add(ex.Message);
                responses.Add(ex.InnerException.Message);
                responses.Add(ex.StackTrace);
            }

            MessageBox.Show("OperationCompeleted");

        }

        private async Task<string> SendPodReq(string transactionId)
        {
          

            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("GET"),
                RequestUri = new Uri(CoreUrl.Text+$"?uniqueId={transactionId}&size=10&offset=0")
            };

            httpRequest.Headers.Add("_token_", ApiKey.Text);
            httpRequest.Headers.Add("_token_issuer_", "1");

            string responseBody;
            using (var httpClient = new HttpClient())
            {
              
                var httpResponse = await httpClient.SendAsync(httpRequest);
                responseBody = await httpResponse.Content.ReadAsStringAsync();

            }

            return responseBody;
        }

    }


    public static class Extension
    {

        public static string GenerateNewTid(string organizationPerfix, string organization, bool isGenerateFourPartTrxId = true)
        {
            string trxId;
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            organization = organizationPerfix + organization;
            if (isGenerateFourPartTrxId)
            {
                var date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                trxId = $"{organization}-{guid}-{date}-{(organization + guid + date).GetStringCheckSum()}";
            }
            else
                trxId = $"{organization}-{guid}-{(organization + guid).GetStringCheckSum()}";


            return trxId;
        }

        public static int GetStringCheckSum(this string input) => input.Sum(c => c);
    }
}
