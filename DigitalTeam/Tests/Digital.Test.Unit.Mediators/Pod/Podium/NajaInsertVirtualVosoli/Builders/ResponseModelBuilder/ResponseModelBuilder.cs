using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Shared;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnSuccessResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildInValidResponseModel().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.FaultError }, BuildValidFaultResponseModel().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildUnSuccessErrorResponseModel().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildUnSuccessInvalidStatusResponseModel().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidResponseValue
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError } , null),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError } , string.Empty),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError } , "  "),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError } , "{'title':'test'}")
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessNullResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.FaultError }, BuildBaseNullValidModel().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultInResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultEnvelope().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultBody().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidThirdPartyResult
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , BuildInvalidThirdPartyResult().ToSafeJson())
                };

                return theoryData;
            }
        }

        public static Response BuildValidRepeatedResponseModel()
        {
            var innerResult = BuildValidInnerResponseModel(BuildValidAddInfoResponseModel(), null);
            innerResult.Envelope.Body.AddInfoResponse.Return.ErrorCode = "400";
            var response = BuildValidResponseModel(innerResult);
            response.Result.StatusCode = 207;
            return response;
        }

        private static Response BuildValidFaultResponseModel()
        {
            var innerResult = BuildValidInnerResponseModel(null, BuildFaultResponseModel());
            var response = BuildValidResponseModel(innerResult);
            response.Result.StatusCode = 207;
            return response;
        }

        private static Response BuildUnSuccessErrorResponseModel()
        {
            var innerResult = BuildValidInnerResponseModel(BuildValidAddInfoResponseModel(), null);
            innerResult.Envelope.Body.AddInfoResponse.Return.ErrorCode = "300";
            var response = BuildValidResponseModel(innerResult);
            response.Result.StatusCode = 207;
            return response;
        }

        private static Response BuildUnSuccessInvalidStatusResponseModel()
        {
            var response = BuildValidResponseModel(BuildValidInnerResponseModel(BuildValidAddInfoResponseModel(), null));
            response.Result.StatusCode = 207;
            return response;
        }

        private static Response BuildNullResultInResult()
        {
            var response = BuildInValidResponseModel();
            response.HasError = false;
            return response;
        }

        private static Response BuildNullResultEnvelope()
        {
            var innerResult = new ResponseInnerResult()
            {
                Envelope = null
            };
            return BuildValidResponseModel(innerResult);
        }

        private static Response BuildNullResultBody()
        {
            var innerResult = new ResponseInnerResult()
            {
                Envelope = new ResponseEnvelope()
                {
                    Body = null
                }
            };
            return BuildValidResponseModel(innerResult);
        }

        public static Response BuildInvalidThirdPartyResult()
        {
            var innerResult = BuildValidInnerResponseModel(BuildValidAddInfoResponseModel(), null);
            innerResult.Envelope.Body.AddInfoResponse.Return.ErrorCode = "100";
            return BuildValidResponseModel(innerResult);
        }
    }
}
