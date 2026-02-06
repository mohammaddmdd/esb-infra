using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels;

namespace Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidSuccessfulModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidSuccessfulModel = BuildSuccessfulModel();
        }

        private static Response BuildSuccessfulModel()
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
                            ResponseType = "0",
                            ResponseDesc = "عمليات با موفقيت انجام شد",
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
