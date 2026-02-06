using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Newtonsoft.Json;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public ResponseModelBuilder()
        {
            BillInquiryUnsuccessModel = JsonConvert.DeserializeObject<Response>(PodBillInquiryNullStatus);
            BillInquiryDownModel = JsonConvert.DeserializeObject<Response>(PodBillInquiryDownMsg);
            BillInquiryEmptyStatusModel = JsonConvert.DeserializeObject<Response>(PodBillInquiryEmptyStatus);
            BillInquiryWithOutStatusModel = JsonConvert.DeserializeObject<Response>(PodBillInquiryWithOutStatus);
            BillInquiryBillPaid = JsonConvert.DeserializeObject<Response>(BillAllReadyPaid);
            PodThirdPartyUnsuccess = PodThirdPartyUnsuccessModel();
            ValidTeleKishFailedModel = BuildTeleKishFailedModel();
        }

        public static Response BillInquiryUnsuccessModel { get; set; }
        public static Response BillInquiryDownModel { get; set; }
        public static Response BillInquiryEmptyStatusModel { get; set; }
        public static Response BillInquiryWithOutStatusModel { get; set; }
        public static Response BillInquiryBillPaid { get; set; }
        public Response PodThirdPartyUnsuccess { get; set; }
        public Response ValidTeleKishFailedModel { get; }

        public static readonly string PodBillInquiryNullStatus = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3182546915\",\"errorCode\":0,\"count\":0,\"ott\":\"84fc42160b8233d7\",\"result\":{\"result\":\"{\\\"Status\\\":null,\\\"Message\\\":\\\"Success\\\",\\\"Data\\\":{\\\"Amount\\\":\\\"\\\",\\\"BillId\\\":\\\"\\\",\\\"PayId\\\":\\\"\\\",\\\"Date\\\":\\\"\\\"}}\",\"header\":{\"Keep-Alive\":\"timeout=65\",\"AR-PoweredBy\":\"Arvan Cloud (arvancloud.com)\",\"AR-ATIME\":\"0.608\",\"Server\":\"ArvanCloud\",\"Connection\":\"keep-alive\",\"Upgrade\":\"h2,h2c\",\"Date\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"Accept-Ranges\":\"bytes\",\"AR-Request-ID\":\"9a25a0df9eb5e9de6c5e515d149a8ebc\",\"Cache-Control\":\"max-age=0\",\"AR-SID\":\"2011\",\"Vary\":\"Authorization,Accept-Encoding,User-Agent\",\"Expires\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"X-XSS-Protection\":\"1; mode=block\",\"Content-Type\":\"application/json\"},\"statusCode\":200}}";
        public static readonly string PodBillInquiryEmptyStatus = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3182546915\",\"errorCode\":0,\"count\":0,\"ott\":\"84fc42160b8233d7\",\"result\":{\"result\":\"{\\\"Status\\\":\\\"\\\",\\\"Message\\\":\\\"Success\\\",\\\"Data\\\":{\\\"Amount\\\":\\\"\\\",\\\"BillId\\\":\\\"\\\",\\\"PayId\\\":\\\"\\\",\\\"Date\\\":\\\"\\\"}}\",\"header\":{\"Keep-Alive\":\"timeout=65\",\"AR-PoweredBy\":\"Arvan Cloud (arvancloud.com)\",\"AR-ATIME\":\"0.608\",\"Server\":\"ArvanCloud\",\"Connection\":\"keep-alive\",\"Upgrade\":\"h2,h2c\",\"Date\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"Accept-Ranges\":\"bytes\",\"AR-Request-ID\":\"9a25a0df9eb5e9de6c5e515d149a8ebc\",\"Cache-Control\":\"max-age=0\",\"AR-SID\":\"2011\",\"Vary\":\"Authorization,Accept-Encoding,User-Agent\",\"Expires\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"X-XSS-Protection\":\"1; mode=block\",\"Content-Type\":\"application/json\"},\"statusCode\":200}}";
        public static readonly string PodBillInquiryWithOutStatus = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3182546915\",\"errorCode\":0,\"count\":0,\"ott\":\"84fc42160b8233d7\",\"result\":{\"result\":\"{\\\"Message\\\":\\\"Success\\\",\\\"Data\\\":{\\\"Amount\\\":\\\"\\\",\\\"BillId\\\":\\\"\\\",\\\"PayId\\\":\\\"\\\",\\\"Date\\\":\\\"\\\"}}\",\"header\":{\"Keep-Alive\":\"timeout=65\",\"AR-PoweredBy\":\"Arvan Cloud (arvancloud.com)\",\"AR-ATIME\":\"0.608\",\"Server\":\"ArvanCloud\",\"Connection\":\"keep-alive\",\"Upgrade\":\"h2,h2c\",\"Date\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"Accept-Ranges\":\"bytes\",\"AR-Request-ID\":\"9a25a0df9eb5e9de6c5e515d149a8ebc\",\"Cache-Control\":\"max-age=0\",\"AR-SID\":\"2011\",\"Vary\":\"Authorization,Accept-Encoding,User-Agent\",\"Expires\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"X-XSS-Protection\":\"1; mode=block\",\"Content-Type\":\"application/json\"},\"statusCode\":200}}";
        public static string PodBillInquiryDownMsg = "{     \"hasError\": false,     \"messageId\": 0,     \"referenceNumber\": \"3146380700\",     \"errorCode\": 0,     \"count\": 0,     \"ott\": \"5a54d9934fed1fc9\",     \"result\": {         \"result\": \"<!doctype html><html>       <body bgcolor=\\\"white\\\">              <center><h1>502 ArvanCloud</h1></center>       </body></html>\",         \"header\": {             \"Transfer-Encoding\": \"chunked\",             \"Keep-Alive\": \"timeout=65\",             \"AR-PoweredBy\": \"Arvan Cloud (arvancloud.com)\",             \"AR-ATIME\": \"0.002\",             \"AR-Request-ID\": \"1f337631978873b15a3e4263431cf173\",             \"Server\": \"ArvanCloud\",             \"AR-SID\": \"2080\",             \"Connection\": \"keep-alive\",             \"Date\": \"Wed, 09 Feb 2022 05:41:55 GMT\",             \"Content-Type\": \"text/html;\"         },         \"statusCode\": 502     } }";
        public static string BillAllReadyPaid = "{\"hasError\":false,\"messageId\":0,\"referenceNumber\":\"3182546915\",\"errorCode\":0,\"count\":0,\"ott\":\"84fc42160b8233d7\",\"result\":{\"result\":\"{\\\"Status\\\":0,\\\"Message\\\":\\\"Success\\\",\\\"Data\\\":{\\\"Amount\\\":\\\"\\\",\\\"BillId\\\":\\\"\\\",\\\"PayId\\\":\\\"\\\",\\\"Date\\\":\\\"\\\"}}\",\"header\":{\"Keep-Alive\":\"timeout=65\",\"AR-PoweredBy\":\"Arvan Cloud (arvancloud.com)\",\"AR-ATIME\":\"0.608\",\"Server\":\"ArvanCloud\",\"Connection\":\"keep-alive\",\"Upgrade\":\"h2,h2c\",\"Date\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"Accept-Ranges\":\"bytes\",\"AR-Request-ID\":\"9a25a0df9eb5e9de6c5e515d149a8ebc\",\"Cache-Control\":\"max-age=0\",\"AR-SID\":\"2011\",\"Vary\":\"Authorization,Accept-Encoding,User-Agent\",\"Expires\":\"Wed, 16 Feb 2022 13:12:52 GMT\",\"X-XSS-Protection\":\"1; mode=block\",\"Content-Type\":\"application/json\"},\"statusCode\":200}}";

        private static Response BuildTeleKishFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = RandomGenerator.LongMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(6),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(5),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(4),
                Message = RandomGenerator.StringMaker.Get(),
                Result = null,
            };
        }


        private static Response PodThirdPartyUnsuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = RandomGenerator.LongMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(6),
                Count = RandomGenerator.IntegerMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(6),
                Result = null,
            };
        }
        public static TheoryData<InputTest> UnSuccessPodThirdPartyResultOfResult
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodBillInquiryNullStatus,null),

                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnSuccessPodThirdpartyEmptyStatus
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodBillInquiryEmptyStatus,null),
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> UnSuccessPodThirdpartyWithOutStatus
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },PodBillInquiryWithOutStatus,null),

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
        public static TheoryData<InputTest> PodBillAllReadyPaid
        {

            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequestTimeout.ToSafeInt() },BillAllReadyPaid,null)
                };

                return theoryData;
            }
        }

    }
}
