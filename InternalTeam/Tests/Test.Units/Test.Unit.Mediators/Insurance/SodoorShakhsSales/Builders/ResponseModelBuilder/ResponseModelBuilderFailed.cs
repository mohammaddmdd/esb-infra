using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.OperationFailedProblem.ToInt() },
                        RequestBody = BuildInvalidPaymentId()
                    } 
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvalidPaymentId()
        {
            return $@"{{""success"":false,
""hasError"":true,
""validations"":[{{""name"":""{RandomGenerator.StringMaker.Get()}"",
""errMsgKey"":""{RandomGenerator.StringMaker.Get()}"",
""parameters"":[],
""warning"":false}}],
""parameter"":null,
""vahedPooli"":null,
""shomarehBimehnameh"":null,
""shomarehBimehnamehMarkazi"":null,
""id"":null,
""karshnasiID"":null,
""tarhSodoorIDList"":[],
""asnadMaaliList"":[],
""haghbimehKhales"":null,
""maaliat"":null,
""avarez"":null,
""haghbimeh"":null,
""haghBimehDetailList"":[],
""darsadTakhfifSales"":null,
""darsadTakhfifHavades"":null,
""tedaadSaalAdamKhesaratSales"":null,
""tedaadSaalAdamKhesaratHavades"":null}}";

        }

        
        #endregion
    }
}
