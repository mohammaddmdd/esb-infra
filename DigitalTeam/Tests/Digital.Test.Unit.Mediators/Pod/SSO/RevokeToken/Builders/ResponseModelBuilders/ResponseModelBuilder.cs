using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Providers;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : PodSSOProviderModel<ResponseTest>
    {
        public ResponseModelBuilder() : base() { }
        static ResponseModelBuilder()
        {
            BuildNullPerProeprties();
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
