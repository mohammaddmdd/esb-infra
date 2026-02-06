using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Shared;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderNew : PodPodiumProviderModel<Response, ResponseInnerResult>
    {
        public static Response SuccsessModel { get; private set; }
        static ResponseModelBuilderNew()
        {
            SuccsessModel = BuildSuccessModel();
        }

        public static Response BuildSuccessModel()
        {
            return BuildSuccessResponse(new List<PropertyDetail>());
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

        private static Response BuildValidRecordNotFoundResponse()
        {
            var innerResult = ThirdPartyProviderModel<ResponseInnerResult>.BuildSuccessModel(new List<PropertyDetail>());
            innerResult.Envelope.Body.NigcBillWSResponse = null;
            return BuildConditionalInnerResultResponse(innerResult.ToSafeJson());
        }

        private static Response BuildValidRecordNotFoundResult()
        {
            var innerResult = ThirdPartyProviderModel<ResponseInnerResult>.BuildSuccessModel(new List<PropertyDetail>());
            innerResult.Envelope.Body.NigcBillWSResponse.NigcBillWSResult = null;
            return BuildConditionalInnerResultResponse(innerResult.ToSafeJson());
        }

        private static Response BuildNullResult()
        {
            var response = BuildConditionalInnerResultResponse("");
            response.Result = null;
            return response;
        }

        private static Response BuildNullResultInResult()
        {
            return BuildConditionalInnerResultResponse("");
        }

        private static Response BuildNullResultEnvelope()
        {
            var innerResult = ThirdPartyProviderModel<ResponseInnerResult>.BuildSuccessModel(new List<PropertyDetail>());
            innerResult.Envelope = null;
            return BuildConditionalInnerResultResponse(innerResult.ToSafeJson());
        }

        private static Response BuildNullResultBody()
        {
            var innerResult = ThirdPartyProviderModel<ResponseInnerResult>.BuildSuccessModel(new List<PropertyDetail>());
            innerResult.Envelope.Body = null;
            return BuildConditionalInnerResultResponse(innerResult.ToSafeJson());
        }

    }
}