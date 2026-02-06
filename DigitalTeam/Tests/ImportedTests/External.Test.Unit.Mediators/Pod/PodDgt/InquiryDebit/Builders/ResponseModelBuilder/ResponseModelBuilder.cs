using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }
        public Response ValidTeleKishFailedModel { get; }
        public  Response InquiryDebitEmptyResponseTypeModel { get; set; }
        public  Response InquiryDebitWithOutResponseTypeModel { get; set; }
        public  Response InquiryDebitWitNullResponseTypeModel { get; set; }
        public Response InquiryDebitDownModel { get; set; }


        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
            ValidTeleKishFailedModel = BuildTeleKishFailedModel();
            InquiryDebitWitNullResponseTypeModel = JsonConvert.DeserializeObject<Response>(PodInquiryDebitNullResponseType);
            InquiryDebitEmptyResponseTypeModel = JsonConvert.DeserializeObject<Response>(PodInquiryDebitEmptyResponseType);
            InquiryDebitWithOutResponseTypeModel = JsonConvert.DeserializeObject<Response>(PodInquiryDebitWithOutEmptyResponseType);
            InquiryDebitDownModel = JsonConvert.DeserializeObject<Response>(PodInquiryDebitDownMsg);
        }

        public static readonly string PodInquiryDebitNullResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3132222307\",\"errorCode\":0,\"count\":0,\"ott\":\"5d4be9d3df9f9ab5\",\"result\":{\"result\":\"{\\\"inquiryDebitResult\\\":{\\\"responseType\\\":null,\\\"responseDesc\\\":\\\"\\\",\\\"subscriber\\\":\\\"\\\",\\\"amount\\\":\\\"\\\",\\\"billId\\\":\\\"0\\\",\\\"payId\\\":\\\"\\\",\\\"period\\\":\\\"\\\",\\\"refId\\\":\\\"\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Sun,06Feb202210:03:12GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string PodInquiryDebitEmptyResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3132222307\",\"errorCode\":0,\"count\":0,\"ott\":\"5d4be9d3df9f9ab5\",\"result\":{\"result\":\"{\\\"inquiryDebitResult\\\":{\\\"responseType\\\":\\\"\\\",\\\"responseDesc\\\":\\\"\\\",\\\"subscriber\\\":\\\"\\\",\\\"amount\\\":\\\"\\\",\\\"billId\\\":\\\"0\\\",\\\"payId\\\":\\\"\\\",\\\"period\\\":\\\"\\\",\\\"refId\\\":\\\"\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Sun,06Feb202210:03:12GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string PodInquiryDebitWithOutEmptyResponseType = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3132222307\",\"errorCode\":0,\"count\":0,\"ott\":\"5d4be9d3df9f9ab5\",\"result\":{\"result\":\"{\\\"inquiryDebitResult\\\":{\\\"responseDesc\\\":\\\"\\\",\\\"subscriber\\\":\\\"\\\",\\\"amount\\\":\\\"\\\",\\\"billId\\\":\\\"0\\\",\\\"payId\\\":\\\"\\\",\\\"period\\\":\\\"\\\",\\\"refId\\\":\\\"\\\"}}\",\"header\":{\"Transfer-Encoding\":\"chunked\",\"X-Cache\":\"MISSfromkhatam-pr\",\"Server\":\"openresty\",\"Access-Control-Allow-Methods\":\"GET,POST,OPTIONS,PUT,DELETE\",\"Connection\":\"keep-alive\",\"Date\":\"Sun,06Feb202210:03:12GMT\",\"Access-Control-Allow-Headers\":\"DNT,User-Agent,X-Requested-With,If-Modified-Since,Cache-Control,Content-Type,Range,Authorization,key\",\"Via\":\"1.1khatam-pr(squid/4.10)\",\"Access-Control-Expose-Headers\":\"Content-Length,Content-Range\",\"X-Cache-Lookup\":\"MISSfromkhatam-pr:3129\",\"Vary\":\"Accept-Encoding\",\"X-XSS-Protection\":\"1;mode=block\",\"Content-Type\":\"application/json;charset=utf-8\"},\"statusCode\":200}}";
        public static readonly string PodInquiryDebitDownMsg = "{     \"hasError\": false,     \"messageId\": 0,     \"referenceNumber\": \"3146380700\",     \"errorCode\": 0,     \"count\": 0,     \"ott\": \"5a54d9934fed1fc9\",     \"result\": {         \"result\": \"<!doctype html><html>       <body bgcolor=\\\"white\\\">              <center><h1>502 ArvanCloud</h1></center>       </body></html>\",         \"header\": {             \"Transfer-Encoding\": \"chunked\",             \"Keep-Alive\": \"timeout=65\",             \"AR-PoweredBy\": \"Arvan Cloud (arvancloud.com)\",             \"AR-ATIME\": \"0.002\",             \"AR-Request-ID\": \"1f337631978873b15a3e4263431cf173\",             \"Server\": \"ArvanCloud\",             \"AR-SID\": \"2080\",             \"Connection\": \"keep-alive\",             \"Date\": \"Wed, 09 Feb 2022 05:41:55 GMT\",             \"Content-Type\": \"text/html;\"         },         \"statusCode\": 502     } }";

        public static TheoryData<InputTest> UnSuccessPodThirdpartyEmptyResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodInquiryDebitEmptyResponseType,null),
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnSuccessPodThirdpartyWithOuTResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodInquiryDebitWithOutEmptyResponseType,null),

                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnSuccessPodThirdpartyWithNullResponseType
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodInquiryDebitNullResponseType,null)
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnSuccessPodThirdpartyDown
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodInquiryDebitDownMsg,null)
                };

                return theoryData;
            }
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = "193",
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = "شناسه محصول را وارد نمایید"
            };
        }

        private static Response BuildTeleKishFailedModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = "0",
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Result = new ResponseResult
                {
                    Result = new ResponseInquiryDebit
                    {
                        InquiryDebitResult = new ResponseInquiryDebitResult
                        {
                            ResponseType = "25",
                            ResponseDesc = "مقدار پارامتر نوع دوره باید 0 یا 1 باشد",
                            Subscriber = RandomGenerator.StringMaker.GetNumeric(10),
                            Amount = RandomGenerator.StringMaker.GetNumeric(10),
                            BillId = RandomGenerator.StringMaker.GetNumeric(10),
                            PayId = RandomGenerator.StringMaker.GetNumeric(10),
                            RefId = RandomGenerator.StringMaker.GetNumeric(10),
                            Period = RandomGenerator.StringMaker.GetNumeric(10)
                        }
                    }.ToJson(),
                    Header = new ResponseHeader()
                    {
                        TransferEncoding = RandomGenerator.StringMaker.Get(10),
                        XCache = RandomGenerator.StringMaker.Get(20),
                        Server = Faker.Company.Name(),
                        Connection = RandomGenerator.StringMaker.Get(10),
                        AccessControlAllowMethods = RandomGenerator.StringMaker.Get(30),
                        Via = RandomGenerator.StringMaker.Get(10),
                        AccessControlExposeHeaders = RandomGenerator.StringMaker.GetNumeric(2),
                        Date = RandomGenerator.StringMaker.GetDateTimeNow(),
                        AccessControlAllowHeaders = RandomGenerator.StringMaker.Get(20),
                        XCacheLookup = RandomGenerator.StringMaker.Get(20),
                        Vary = RandomGenerator.StringMaker.Get(20),
                        XXSSProtection = RandomGenerator.StringMaker.Get(10),
                        ContentType = RandomGenerator.StringMaker.Get(5)
                    },
                    StatusCode = 200
                }
            };
        }
    }
}
