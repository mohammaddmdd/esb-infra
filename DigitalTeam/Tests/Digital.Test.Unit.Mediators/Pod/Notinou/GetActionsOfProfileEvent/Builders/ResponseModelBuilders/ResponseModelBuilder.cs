using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Builders.ResponseModelBuilders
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
    }
}
