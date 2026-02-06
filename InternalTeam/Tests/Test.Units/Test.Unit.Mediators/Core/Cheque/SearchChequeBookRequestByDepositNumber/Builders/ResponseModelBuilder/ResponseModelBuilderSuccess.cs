using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Builders.ResponseModelBuilder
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
            return $@"<list><com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO>
                      <committedDepositNumber>{RandomGenerator.StringMaker.Get()}</committedDepositNumber>
                      <requestDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</requestDate>
                      <requestCode>{RandomGenerator.StringMaker.Get()}</requestCode>
                      <requestBranch>{RandomGenerator.StringMaker.Get()}</requestBranch>
                      <personnelCode>{RandomGenerator.StringMaker.Get()}</personnelCode>
                      <chequeType>{RandomGenerator.StringMaker.Get()}</chequeType>
                      <chequeBookCount>{RandomGenerator.StringMaker.Get()}</chequeBookCount>
                      <status>{RandomGenerator.StringMaker.Get()}</status>
                      <rsCode>CHQ_1</rsCode>
                     <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                     <otherValues/>
                     <errorMessage></errorMessage>
                     <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                     <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                     <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                     </com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO>
                    <com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO>
                      <committedDepositNumber>{RandomGenerator.StringMaker.Get()}</committedDepositNumber>
                      <requestDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</requestDate>
                      <requestCode>{RandomGenerator.StringMaker.Get()}</requestCode>
                      <requestBranch>{RandomGenerator.StringMaker.Get()}</requestBranch>
                      <personnelCode>{RandomGenerator.StringMaker.Get()}</personnelCode>
                      <chequeType>{RandomGenerator.StringMaker.Get()}</chequeType>
                      <chequeBookCount>{RandomGenerator.StringMaker.Get()}</chequeBookCount>
                      <status>{RandomGenerator.StringMaker.Get()}</status>
                      <rsCode>CHQ_1</rsCode>
                     <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                     <otherValues/>
                     <errorMessage></errorMessage>
                     <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                     <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                     <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                     </com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO>
                    <com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO>
                      <committedDepositNumber>{RandomGenerator.StringMaker.Get()}</committedDepositNumber>
                      <requestDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</requestDate>
                      <requestCode>{RandomGenerator.StringMaker.Get()}</requestCode>
                      <requestBranch>{RandomGenerator.StringMaker.Get()}</requestBranch>
                      <personnelCode>{RandomGenerator.StringMaker.Get()}</personnelCode>
                      <chequeType>{RandomGenerator.StringMaker.Get()}</chequeType>
                      <chequeBookCount>{RandomGenerator.StringMaker.Get()}</chequeBookCount>
                      <status>{RandomGenerator.StringMaker.Get()}</status>
                      <rsCode>CHQ_1</rsCode>
                     <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                     <otherValues/>
                     <errorMessage></errorMessage>
                     <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                     <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                     <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                     </com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO></list>";
        }
        #endregion
    }
}
