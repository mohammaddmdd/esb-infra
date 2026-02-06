using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        #region PrivateMethods
        private string BuildValidModel()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                    <coreRequestId>{RandomGenerator.StringMaker.Get()}</coreRequestId>
                    <bankCode>{RandomGenerator.StringMaker.Get()}</bankCode>
                    <branchCode>{RandomGenerator.StringMaker.Get()}</branchCode>
                    <iban>{RandomGenerator.StringMaker.Get()}</iban>
                    <pageCount>{RandomGenerator.StringMaker.GetNumeric(5)}</pageCount>
                    <accountOwners>
                    <string>{RandomGenerator.StringMaker.Get()}</string>
                    </accountOwners>
                    <signers>
                    <string>{RandomGenerator.StringMaker.Get()}</string>
                    <string>{RandomGenerator.StringMaker.Get()}</string>
                    </signers>
                    <rsCode>CHQ_1</rsCode>
                    <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                    <otherValues/>
                    <errorMessage></errorMessage>
                    <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                    <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                    <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        #endregion
    }
}
