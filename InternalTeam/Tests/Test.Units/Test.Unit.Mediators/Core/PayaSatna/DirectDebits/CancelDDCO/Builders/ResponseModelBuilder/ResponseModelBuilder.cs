using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;


namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { Unit.Shared.Resources.ThirdParty.Core.DD_01.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        public InputTest OutFlowInvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToSafeInt() },
                    RequestBody = BuildInvalidModel()
                };
            }
        }

        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
 <rsCode>DD_01</rsCode>
 <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
 <otherValues/>
 <errorMessage></errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
 <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
 <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private string BuildInvalidModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
 <rsCode>DD_80</rsCode>
 <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
 <otherValues/>
 <errorMessage></errorMessage>
 <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
 <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
 <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
        #endregion
    }
}
