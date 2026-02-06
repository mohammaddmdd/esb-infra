using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {

            return $@"<list><com.fanap.business.deposit.service.valueobjects.CloseCurrentSavingDepositsVO>
<depositNumber>{RandomGenerator.StringMaker.Get()}</depositNumber>
<iban>{RandomGenerator.StringMaker.Get()}</iban>
<depositCloseStatus>{RandomGenerator.StringMaker.Get()}</depositCloseStatus>
<depositCloseStatusMessage>{RandomGenerator.StringMaker.Get()}</depositCloseStatusMessage>
<rsCode>DE_01</rsCode>
<transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
<otherValues/>
<errorMessage></errorMessage>
<responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
<requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
<responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.service.valueobjects.CloseCurrentSavingDepositsVO></list>";

        }
        #endregion
    }
}
