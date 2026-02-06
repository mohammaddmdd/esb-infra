using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
using Newtonsoft.Json;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }
        public Response ValidVosolTeleKishFailedModel { get; }
        public Response VirtualBillReceiptNullResponseTypeModel { get; }
        public Response VirtualBillReceiptEmptyResponseTypeModel { get; }
        public Response VirtualBillReceiptWithoutResponseTypeModel { get; }
        public Response VirtualBillReceiptNullResultModel { get; }
        public static Response VirtualBillReceiptDownModel { get; set; }


        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
            VirtualBillReceiptNullResponseTypeModel = JsonConvert.DeserializeObject<Response>(VirtualBillReceiptNullResponseType);
            VirtualBillReceiptEmptyResponseTypeModel = JsonConvert.DeserializeObject<Response>(VirtualBillReceiptEmptyResponseType);
            VirtualBillReceiptWithoutResponseTypeModel = JsonConvert.DeserializeObject<Response>(VirtualBillReceiptWithoutResponseType);
            VirtualBillReceiptNullResultModel = JsonConvert.DeserializeObject<Response>(VirtualBillReceiptNullResult);
            VirtualBillReceiptDownModel = JsonConvert.DeserializeObject<Response>(PodVirtualBillReceiptDownMsg);
        }
        public static readonly string VirtualBillReceiptNullResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3257137133\",\"errorCode\":0,\"count\":0,\"ott\":\"ff2b503f5baf7d6\",\"result\":{\"result\":\"{\\\"insertVirtualVosoliResult\\\":{\\\"responseType\\\":null,\\\"responseDesc\\\":\\\"عملياتباموفقيتانجامگرديد.\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Thu,03Mar202207:05:47GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string VirtualBillReceiptWithoutResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3257137133\",\"errorCode\":0,\"count\":0,\"ott\":\"ff2b503f5baf7d6\",\"result\":{\"result\":\"{\\\"insertVirtualVosoliResult\\\":{\\\"responseDesc\\\":\\\"عملياتباموفقيتانجامگرديد.\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Thu,03Mar202207:05:47GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string VirtualBillReceiptEmptyResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3257137133\",\"errorCode\":0,\"count\":0,\"ott\":\"ff2b503f5baf7d6\",\"result\":{\"result\":\"{\\\"insertVirtualVosoliResult\\\":{\\\"responseType\\\":\\\"\\\",\\\"responseDesc\\\":\\\"عملياتباموفقيتانجامگرديد.\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Thu,03Mar202207:05:47GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string VirtualBillReceiptNullResult = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3257137133\",\"errorCode\":0,\"count\":0,\"ott\":\"ff2b503f5baf7d6\",\"result\":{\"result\":null,\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Thu,03Mar202207:05:47GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static string PodVirtualBillReceiptDownMsg = "{     \"hasError\": false,     \"messageId\": 0,     \"referenceNumber\": \"3146380700\",     \"errorCode\": 0,     \"count\": 0,     \"ott\": \"5a54d9934fed1fc9\",     \"result\": {         \"result\": \"<!doctype html><html>       <body bgcolor=\\\"white\\\">              <center><h1>502 ArvanCloud</h1></center>       </body></html>\",         \"header\": {             \"Transfer-Encoding\": \"chunked\",             \"Keep-Alive\": \"timeout=65\",             \"AR-PoweredBy\": \"Arvan Cloud (arvancloud.com)\",             \"AR-ATIME\": \"0.002\",             \"AR-Request-ID\": \"1f337631978873b15a3e4263431cf173\",             \"Server\": \"ArvanCloud\",             \"AR-SID\": \"2080\",             \"Connection\": \"keep-alive\",             \"Date\": \"Wed, 09 Feb 2022 05:41:55 GMT\",             \"Content-Type\": \"text/html;\"         },         \"statusCode\": 502     } }";
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(5),
                ErrorCode = "489",
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(5),
                Message = RandomGenerator.StringMaker.Get()
            };

        }

        public static TheoryData<InputTest> WithoutResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },VirtualBillReceiptWithoutResponseType,null)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> EmptyResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },VirtualBillReceiptEmptyResponseType,null)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },VirtualBillReceiptNullResponseType,null)
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullResult
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },VirtualBillReceiptNullResult,null)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> PodVirtualBillReceiptDown
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodVirtualBillReceiptDownMsg,null)
                };

                return theoryData;
            }
        }
    }
}
