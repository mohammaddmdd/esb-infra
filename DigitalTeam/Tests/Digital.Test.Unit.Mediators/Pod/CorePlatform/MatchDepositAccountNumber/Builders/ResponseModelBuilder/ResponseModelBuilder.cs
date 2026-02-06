using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Models;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Digital.Test.Unit.Shared.Resources;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MatchDepositAccountNumber.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : CorePlatform2ProviderModel<ResponseTest>
    {
        public ResponseModelBuilder() : base() { }

        static ResponseModelBuilder()
        {
            BuildNullPerProeprties();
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