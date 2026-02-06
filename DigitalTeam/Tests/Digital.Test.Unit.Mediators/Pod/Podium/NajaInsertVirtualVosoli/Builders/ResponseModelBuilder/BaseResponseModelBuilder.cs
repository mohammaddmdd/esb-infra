using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseInnerResult ValidResponseInnerModel { get; private set; }
        public static Response ValidResponseModel { get; private set; }

        static BaseResponseModelBuilder()
        {
            ValidResponseInnerModel = BuildValidInnerResponseModel(BuildValidAddInfoResponseModel(), null);
            ValidResponseModel = BuildValidResponseModel(ValidResponseInnerModel);
        }

        public static Response BuildInValidResponseModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.Get(),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
            };
        }

        public static Response BuildValidResponseModel(ResponseInnerResult result)
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.Get(),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                Result = new ResponseResult
                {
                    Result = result.ToJson(),
                    StatusCode = 200
                }
            };
        }

        public static ResponseFault BuildFaultResponseModel()
        {
            return new ResponseFault()
            {
                FaultString = RandomGenerator.StringMaker.Get(),
                FaultCode = RandomGenerator.StringMaker.Get()
            };
        }

        public static ResponseAddInfoResponse BuildValidAddInfoResponseModel()
        {
            return new ResponseAddInfoResponse()
            {
                Return = new ResponseReturn()
                {
                    ErrorCode = "0",
                    Message = RandomGenerator.StringMaker.Get(),
                    Version = RandomGenerator.StringMaker.Get()
                }
            };
        }

        public static ResponseInnerResult BuildValidInnerResponseModel(ResponseAddInfoResponse responseAddInfoResponse, ResponseFault responseFault)
        {
            return new ResponseInnerResult()
            {
                Envelope = new ResponseEnvelope()
                {
                    Body = new ResponseBody()
                    {
                        AddInfoResponse = responseAddInfoResponse,
                        Fault = responseFault
                    }
                }
            };
        }

        public static ResponseInnerResult BuildBaseNullValidInnerResultModel()
        {
            return new ResponseInnerResult()
            {
                Envelope = new ResponseEnvelope()
                {
                    Body = new ResponseBody()
                    {
                        AddInfoResponse = new ResponseAddInfoResponse()
                        {
                            Return = new ResponseReturn()
                            {
                                ErrorCode = null,
                                Message = null,
                                Version = null
                            }
                        },
                        Fault = new ResponseFault()
                        {
                            FaultCode = null,
                            FaultString = null
                        }
                    }
                }
            };
        }
        public static Response BuildBaseNullValidModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = null,
                ReferenceNumber = null,
                ErrorCode = "0",
                Count = null,
                Ott = null,
                Result = new ResponseResult()
                {
                    StatusCode = 200,
                    Result = BuildBaseNullValidInnerResultModel().ToSafeJson()
                }
            };
        }

    }
}


