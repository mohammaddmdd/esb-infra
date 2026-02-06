using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RecordNotFoundGeneral.ToInt() },
                        RequestBody = BuildInvalidCheque()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidCheque()
        {
            return $@"<list/>";
        }
        #endregion
    }
}