using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder :BaseResponseModelBuilder
    {
        static ResponseModelBuilder()
        {
            BillInquiryDownModel = JsonConvert.DeserializeObject<Response>(PodBillInquiryDownMsg);
        }
        public static Response BillInquiryDownModel { get; }

        public static string PodBillInquiryDownMsg = "{     \"hasError\": false,     \"messageId\": 0,     \"referenceNumber\": \"3146380700\",     \"errorCode\": 0,     \"count\": 0,     \"ott\": \"5a54d9934fed1fc9\",     \"result\": {         \"result\": \"<!doctype html><html>       <body bgcolor=\\\"white\\\">              <center><h1>502 ArvanCloud</h1></center>       </body></html>\",         \"header\": {             \"Transfer-Encoding\": \"chunked\",             \"Keep-Alive\": \"timeout=65\",             \"AR-PoweredBy\": \"Arvan Cloud (arvancloud.com)\",             \"AR-ATIME\": \"0.002\",             \"AR-Request-ID\": \"1f337631978873b15a3e4263431cf173\",             \"Server\": \"ArvanCloud\",             \"AR-SID\": \"2080\",             \"Connection\": \"keep-alive\",             \"Date\": \"Wed, 09 Feb 2022 05:41:55 GMT\",             \"Content-Type\": \"text/html;\"         },         \"statusCode\": 502     } }";
        

        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.Result.Result)}",c=>string.Empty),
                         DestructionSetting.Set($"{nameof(Response.Result.Result)}",c=>null),
                         DestructionSetting.Set($"{nameof(Response.Result)}",c=>null)
                         

                    }))
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> PodBillInquiryDownModel
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodBillInquiryDownMsg,null)
                };

                return theoryData;
            }
        }
    }
}
