using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models.ResponseModels;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : PodPodium2ProviderModel<ResponseTest, ResponseInnerResultTest>
    {
        public ResponseTest UnsuccessInnerResultModel { get; }

        public ResponseModelBuilder() : base()
        {
            SuccessResponseModel = BuildSuccessResponseWithInnerResult(new List<PropertyDetail> { new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" } });
            UnsuccessResponseModel = BuildUnSuccessResponse();
            SuccessResponseWithInvalidInnerResultModel = BuildSuccessResponseWithInvalidInnerResult();
            UnsuccessInnerResultModel = BuildSuccessResponseWithInnerResult(new List<PropertyDetail>{
            new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "100" } });
        }

        static ResponseModelBuilder()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "HasError", "ErrorCode", "Result.Result", "Result" }, new List<PropertyDetail>{
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" } });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "HasError", "ErrorCode"});
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse(new List<PropertyDetail>{
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" } });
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
