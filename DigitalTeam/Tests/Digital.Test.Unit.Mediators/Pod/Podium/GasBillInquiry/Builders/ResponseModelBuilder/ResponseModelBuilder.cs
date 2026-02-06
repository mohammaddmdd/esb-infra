using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Shared;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiry.Builders.ResponseModelBuilder
{
    public  class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> ValidRecordNotFoundResultModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.RecordNotFound }, BuildValidRecordNotFoundResponse().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.RecordNotFound }, BuildValidRecordNotFoundResult().ToJson())
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> InValidResultModel
        {
            get 
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultInResult().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultEnvelope().ToJson()),

                    InputTest.Set(new [] { (int)RsCodeTypes.UnknownError }, BuildNullResultBody().ToJson()),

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

        private static Response BuildValidRecordNotFoundResponse()
        {
            var innerResult = BuildValidInnerResponseModel(null);
            innerResult.Envelope.Body.NigcBillWSResponse = null;
            return BuildValidResponseModel(innerResult);
        }

        private static Response BuildValidRecordNotFoundResult()
        {
            var innerResult = BuildValidInnerResponseModel(null);
            return BuildValidResponseModel(innerResult);
        }

        private static Response BuildNullResult()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                Result = null
            };
        }

        private static Response BuildNullResultInResult()
        {
            var response = BuildValidResponseModel(BuildValidInnerResponseModel(null));
            response.Result.Result = null;
            return response;
        }

        private static Response BuildNullResultEnvelope()
        {
            var innerResult = BuildValidInnerResponseModel(null);
            innerResult.Envelope = null;
            return BuildValidResponseModel(innerResult);
        }

        private static Response BuildNullResultBody()
        {
            var innerResult = BuildValidInnerResponseModel(null);
            innerResult.Envelope.Body = null;
            return BuildValidResponseModel(innerResult);
        }
    }
}
