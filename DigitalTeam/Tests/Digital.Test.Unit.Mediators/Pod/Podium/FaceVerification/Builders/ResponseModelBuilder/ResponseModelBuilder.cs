using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models.ResponseModels;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : PodPodium2ProviderModel<ResponseTest, ResponseInnerResultTest>
    {
        public ResponseTest UnsuccessInnerResultModel { get; }

        public ResponseModelBuilder() : base()
        {
            SuccessResponseModel = BuildSuccessResponseWithInnerResult(new List<PropertyDetail> { new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" } });
            UnsuccessResponseModel = BuildUnSuccessResponse();
            SuccessResponseWithInvalidInnerResultModel = BuildSuccessResponseWithInvalidInnerResult();
            UnsuccessInnerResultModel = BuildSuccessResponseWithInnerResult(new List<PropertyDetail>{
            new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "true" },
            new PropertyDetail() { DataType = ObjectGeneratorDataType.NullableLong , Name = "StatusCode", Value = "100" }});
        }

        static ResponseModelBuilder()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "HasError", "ErrorCode", "ErrorCodeEmpty", "ErrorCodeWhiteSpace", "Result", "Result.Result", "Result.ResultWhiteSpace", "Result.ResultEmpty" }, new List<PropertyDetail>{
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" } });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "HasError", "ErrorCode", "ErrorCodeEmpty", "ErrorCodeWhiteSpace" });
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse(new List<PropertyDetail>{
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" } });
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
    }
}
