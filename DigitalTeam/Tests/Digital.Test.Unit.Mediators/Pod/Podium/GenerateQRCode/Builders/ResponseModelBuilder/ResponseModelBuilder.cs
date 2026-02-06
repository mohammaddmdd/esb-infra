using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResponseModels;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : PodPodium2ProviderModel<ResponseTest, ResponseInnerResultTest>
    {
        public ResponseModelBuilder() : base()
        {
            SuccessResponseModel = BuildSuccessResponse();
            UnsuccessResponseModel = BuildUnSuccessResponse();
            SuccessResponseWithInvalidInnerResultModel = BuildSuccessResponseWithInvalidInnerResult();
        }

        static ResponseModelBuilder()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "HasError" });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "HasError" });
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
            NullPerPropertyResponseInnerResultModels = BuildNullPerPropertyResponseInnerResult();
            NullPerPropertyInnerResultWithSuccessResponseModels = BuildNullPerPropertyInnerResultWithSuccessResponse();
        }

        public static TheoryData<InputTest> SuccessNullPerPropertyModel
        {
            get
            {
                return SuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }
        }

        public static TheoryData<InputTest> UnsuccessNullPerPropertyModel
        {
            get
            {
                return UnsuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.UnknownError);
            }
        }

        public static TheoryData<InputTest> NullPerPropertyModel
        {
            get
            {
                return NullPerPropertyResponseModels.SetInputTest();
            }
        }

        public static TheoryData<InputTest> NullPerPropertyResponseInnerResultModel
        {
            get
            {
                return NullPerPropertyResponseInnerResultModels.SetInputTest();
            }
        }

        public static TheoryData<InputTest> NullPerPropertyInnerResultWithSuccessResponseModel
        {
            get
            {
                return NullPerPropertyInnerResultWithSuccessResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }
        }
    }
}