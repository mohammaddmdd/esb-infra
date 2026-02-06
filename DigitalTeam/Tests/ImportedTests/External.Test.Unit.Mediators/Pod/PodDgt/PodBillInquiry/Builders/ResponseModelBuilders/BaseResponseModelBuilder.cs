using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.PodDgt.PodBillInquiry.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = "0",
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                Result = new ResponseResult()
                {
                    Result = new ResponseInnerResult()
                    {
                        Status = RandomGenerator.IntegerMaker.Get(0,0),
                        Data = new ResponsePodInvoiceBill()
                        {
                            Amount = RandomGenerator.DecimalMaker.Get(),
                            BillId = RandomGenerator.StringMaker.Get(),
                            Date = RandomGenerator.StringMaker.Get(),
                            PayId = RandomGenerator.StringMaker.Get(),
                            Info = RandomGenerator.StringMaker.Get()
                        },
                        Message = RandomGenerator.StringMaker.Get()
                    }.ToJson(),
                    Header = new ResponseHeader()
                    {
                        KeepAlive = RandomGenerator.StringMaker.Get(10),
                        ArPoweredBy = RandomGenerator.StringMaker.Get(20),
                        Server = Faker.Company.Name(),
                        Connection = RandomGenerator.StringMaker.Get(10),
                        ArAtime = RandomGenerator.StringMaker.Get(30),
                        Upgrade = RandomGenerator.StringMaker.Get(10),
                        Date = RandomGenerator.StringMaker.GetNumeric(2),
                        AcceptRanges = RandomGenerator.StringMaker.GetDateTimeNow(),
                        ArRequestId = RandomGenerator.StringMaker.Get(20),
                        ArSid = RandomGenerator.LongMaker.Get(),
                        Vary = RandomGenerator.StringMaker.Get(20),
                        CacheControl = RandomGenerator.StringMaker.Get(10),
                        ContentType = RandomGenerator.StringMaker.Get(5),
                        Expires = RandomGenerator.StringMaker.Get(),
                        XXssProtection=RandomGenerator.StringMaker.Get(10),
                    },
                    StatusCode = 200,

                }


            };
        }
    }
}
