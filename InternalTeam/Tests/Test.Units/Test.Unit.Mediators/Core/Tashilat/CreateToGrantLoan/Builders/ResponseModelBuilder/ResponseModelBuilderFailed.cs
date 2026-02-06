using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.NoIncomeInstallmentCount.ToSafeInt() },
                        requestBody: BuildInvalidModelNonCashIncome(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModel1NonCashAssurance(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModel1CashAssurance(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.InconsistentApprovalReference.ToSafeInt() },
                        requestBody: BuildInvalidModelGrantBranch(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelGrantBranch2(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModel1(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModel2(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.PleaseEnterGrantDepositNumber.ToSafeInt() },
                        requestBody: BuildInvalidModel3(),
                        extraData: null),
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.UnknownError.ToSafeInt() },
                        requestBody: BuildInvalidModelScore(),
                        extraData: null)
                };
            }
        }

        #region PrivateMethods
        private static string BuildInvalidModelNonCashIncome()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_102</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModel1NonCashAssurance()
        {
            return $@"<list>
  <com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <installmentVOs/>
  <rsCode>Lo_1391</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm.ss.fff")}</responseDateTime>
 </com.fanap.business.loan.valueobjects.SearchLoanFileVO>
</list>";
        }
        private static string BuildInvalidModel1CashAssurance()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_1203</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModelGrantBranch()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_225</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModelGrantBranch2()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_1811</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModel1()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
  <number>{RandomGenerator.StringMaker.Get()}</number>
  <title>{RandomGenerator.StringMaker.Get()}</title>
  <installmentCount>{RandomGenerator.StringMaker.Get()}</installmentCount>
  <debtAmount>{RandomGenerator.StringMaker.Get()}</debtAmount>
  <currencyName>{RandomGenerator.StringMaker.Get()}</currencyName>
  <currencySwiftCode>{RandomGenerator.StringMaker.Get()}</currencySwiftCode>
  <fileState>{RandomGenerator.StringMaker.Get()}</fileState>
  <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
  <remainingMainAmount>{RandomGenerator.StringMaker.Get()}</remainingMainAmount>
  <customerNumber>{RandomGenerator.StringMaker.Get()}</customerNumber>
  <customerName>{RandomGenerator.StringMaker.Get()}</customerName>
  <rsCode>LO_919</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModel2()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
 <installmentVOs/><rsCode>LO_1664</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModel3()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
 <installmentVOs/><rsCode>LO_28</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        private static string BuildInvalidModelScore()
        {
            return $@"<list><com.fanap.business.loan.valueobjects.SearchLoanFileVO>
 <installmentVOs/><rsCode>LO_46</rsCode>
  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</requestDateTime>
  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-hh:mm.ss.fff")}</responseDateTime>
</com.fanap.business.loan.valueobjects.SearchLoanFileVO></list>";
        }
        #endregion
    }
}
