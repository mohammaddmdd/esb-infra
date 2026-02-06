using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : PodNotinou2ProviderModel<ResponseTest>
    {
        public ResponseModelBuilder() : base() { }

        static ResponseModelBuilder()
        {
            BuildNullPerProeprties(new List<string> { "HasError", "ErrorCode", "Content" }, new List<string> { "HasError", "ErrorCode" });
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

        public static TheoryData<InputTest> ContentNullOrEmptyModel
        {
            get
            {
                return BuildCustomizeNullPerPropertyResponse(new List<PropertyDetail>
                       {
                           new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                           new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" }
                       }, new List<string> { "Content" }).SetInputTest(RsCodeResource.RecordNotFoundGeneral);
            }
        }
    }
}