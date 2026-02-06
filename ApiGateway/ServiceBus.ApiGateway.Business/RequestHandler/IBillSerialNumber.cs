using Polly;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    //public interface IBillSerialNumberAction
    //{
    //    Task<(string billSerialNUmber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount);
    //}

    ////public class CoreBillSerialNumber : IBillSerialNumberAction
    ////{
    ////    private readonly IHttpClientFactory _httpClientFactory;

    ////    public CoreBillSerialNumber(IHttpClientFactory httpClientFactory)
    ////    {
    ////        _httpClientFactory = httpClientFactory;
    ////    }

    ////    public async Task<(string billSerialNUmber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
    ////    {
    ////        try
    ////        {
    ////            int GetStringCheckSum(string input)
    ////            {
    ////                int _result = 0;
    ////                foreach (char c in input)
    ////                {
    ////                    _result += c - 48;
    ////                }
    ////                return _result;
    ////            }

    ////            var httpClient = _httpClientFactory.CreateHttpClient();
    ////            HttpRequestMessage httpRequest = GenerateHttpRequestAsync(depositNumber, transferMoneyBillNumber, amount);
    ////            HttpResponseMessage httpResponse = await httpClient.SendAsync(httpRequest);

    ////            var endPointResponse = await httpResponse.Content?.ReadAsStringAsync();
    ////            ICoreBillSerialNumberResult coreResult = null;

    ////            await Policy<ICoreBillSerialNumberResult>
    ////                .Handle<InvalidOperationException>()
    ////                .FallbackAsync(async (cancellationToken) => coreResult = await endPointResponse.XmlDeserialize<DepositBillStructureVO>())
    ////                .ExecuteAsync(async () => coreResult = await endPointResponse.XmlDeserialize<BillSerialNumberVO>());

    ////            var resultValue = (string.Empty, string.Empty);
    ////            if (coreResult.rsCode == "DE_01")
    ////            {
    ////                resultValue = (((BillSerialNumberVO)coreResult).serialNumber, ((BillSerialNumberVO)coreResult).serialNumber);
    ////            }
    ////            else if (coreResult.rsCode == "DE_300")
    ////            {
    ////                var randomUniqueValue = Guid.NewGuid().ToString().Replace("-", string.Empty);
    ////                var uniqueValue = $"{SystemSettings.RequestManagerOptions.CompanyInitial}{randomUniqueValue}";
    ////                var checkSumValue = GetStringCheckSum(uniqueValue);
    ////                var billSerialNumber = $"{SystemSettings.RequestManagerOptions.CompanyCode}/{uniqueValue}/{checkSumValue + 1}";
    ////                resultValue = (billSerialNumber, transferMoneyBillNumber);
    ////            }
    ////            return resultValue;
    ////        }
    ////        catch (Exception exception)
    ////        {
    ////            throw;
    ////            //return await Task.FromResult((string.Empty, ""));
    ////        }
    ////    }

    ////    private HttpRequestMessage GenerateHttpRequestAsync(string depositNumber, string transferMoneyBillNumber, long amount)
    ////    {
    ////        string requestUrl = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerUrl"];
    ////        string username = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerUsername"];
    ////        string password = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerPassword"];
    ////        string ip = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerIP"];
    ////        string currentBranch = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

    ////        HttpRequestMessage httpRequest = new HttpRequestMessage
    ////        {
    ////            Method = new HttpMethod("POST"),
    ////            RequestUri = new Uri(requestUrl)
    ////        };

    ////        var endPointRequestBody =
    ////            $@"<?xml version=""1.0"" encoding=""UTF-8""?>
    ////                <list>
    ////                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
    ////                        <usecase usePattern=""true"" pattern=""get-bill-serialNumber-for-deposit.txt"" subsystem=""deposit"" name=""get-bill-serialNumber-for-deposit"">
    ////                            <request no=""1"">
    ////                            <parameter key=""depositNumber"" value=""{depositNumber}"" type=""constant"" />
    ////                            <parameter key=""value"" value=""{transferMoneyBillNumber}"" type=""constant"" />
    ////                            <parameter key=""amount"" value=""{amount}"" type=""constant"" />
    ////                            </request>
    ////                        </usecase>
    ////                    </usecases>
    ////                </list>";

    ////        List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>
    ////        {
    ////            new KeyValuePair<string, string>("usecaseXML", endPointRequestBody)
    ////        };
    ////        var content = new FormUrlEncodedContent(postData);
    ////        httpRequest.Content = content;
    ////        return httpRequest;
    ////    }
    ////}

    //public class EsbBillSerialNumber : IBillSerialNumberAction
    //{
    //    private readonly IHttpClientFactory _httpClientFactory;
      
    //    public EsbBillSerialNumber(IHttpClientFactory httpClientFactory)
    //    {
    //        _httpClientFactory = httpClientFactory;
    //    }

    //    public async Task<(string billSerialNUmber, string secondaryBillSerialNumber)> GetBillSerialNumber(string depositNumber, string transferMoneyBillNumber, long amount)
    //    {
    //        int GetStringCheckSum(string input)
    //        {
    //            return input.Sum(c => c - 48);
    //        }

    //        var randomUniqueValue = Guid.NewGuid().ToString().Replace("-", string.Empty);
    //        var uniqueValue = $"{SystemSettings.RequestManagerOptions.CompanyInitial}{randomUniqueValue}";
    //        var checkSumValue = GetStringCheckSum(uniqueValue);
    //        var billSerialNumber = $"{SystemSettings.RequestManagerOptions.CompanyCode}/{uniqueValue}/{checkSumValue + 1}";
    //        return await Task.FromResult((billSerialNumber, billSerialNumber));
    //    }
    //}

    //public abstract class ICoreBillSerialNumberResult
    //{
    //    public string rsCode { get; set; }
    //    public string transactionCode { get; set; }
    //    public string errorMessage { get; set; }
    //    public string responseTimeMillis { get; set; }
    //    public string requestDateTime { get; set; }
    //    public string responseDateTime { get; set; }
    //}
    //[XmlType(TypeName = "com.fanap.business.deposit.valueobjects.BillSerialNumberVO")]
    //public class BillSerialNumberVO : ICoreBillSerialNumberResult
    //{
    //    public string serialNumber { get; set; }

    //}

    //[XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.DepositBillStructureVO")]
    //public class DepositBillStructureVO : ICoreBillSerialNumberResult
    //{

    //}

}
