using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models;
using Mediator.Dgt.PodDgt.VirtualBillReceipt.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.VirtualBillReceipt.Builders.ResponseModelBuilders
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
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                MessageId = RandomGenerator.LongMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = new ResponseResult()
                {
                    Result = new ResponseInnerResult()
                    {
                        InsertVirtualVosoliResult = new ResponseInsertVirtualVosoliResult()
                        {
                            ResponseDesc = RandomGenerator.StringMaker.Get(),
                            ResponseType = RandomGenerator.StringMaker.Get(0),
                        }
                    }.ToJson(),
                    Header = new ResponseHeader()
                    {
                        Connection = RandomGenerator.StringMaker.Get(),
                        ContentType = RandomGenerator.StringMaker.Get(),
                        Date = RandomGenerator.StringMaker.Get(),
                        Server = RandomGenerator.StringMaker.Get(),
                        TransferEncoding = RandomGenerator.StringMaker.Get(),
                        Via = RandomGenerator.StringMaker.Get(),
                        XCache = RandomGenerator.StringMaker.Get(),
                        XCacheLookup = RandomGenerator.StringMaker.Get()
                    },
                    StatusCode = RandomGenerator.LongMaker.Get()
                }
            };
        }

    }
}
