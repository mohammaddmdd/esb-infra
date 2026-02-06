using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models.ResponseModels;
using System.Net;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response InvalidModelModel { get; }

        public static ResponseInnerResult ValidResponseInnerResult { get; }

        static BaseResponseModelBuilder()
        {
            ValidResponseInnerResult = BuildValidResponseInnerResult();
            ValidModel = BuildValidModel(ValidResponseInnerResult);
            InvalidModelModel = BuildValidModel(ValidResponseInnerResult);
        }

        private static Response BuildValidModel(ResponseInnerResult responseInnerResult)
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.Get(),
                HasError = false,
                Message = "عمليات با موفقيت انجام شد",
                MessageId = RandomGenerator.LongMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = new ResponseData()
                {
                    Result = responseInnerResult.ToJson(),
                    StatusCode = (int)HttpStatusCode.OK
                }
            };
        }

        private static ResponseInnerResult BuildValidResponseInnerResult()
        {
            return new ResponseInnerResult()
            {
                Envelope = new ResponseEnvelope()
                {
                    Body = new ResponseBody()
                    {
                        InsertVirtualVosoliResponse = new ResponseInsertVirtualVosoliResponse()
                        {
                            InsertVirtualVosoliResult = new ResponseInsertVirtualVosoliResult()
                            {
                                String = new System.Collections.Generic.List<string> { "0", "عملیات با موفقیت انجام شد" }
                            }
                        }
                    }
                }
            };
        }
    }
}