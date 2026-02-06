using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Builders.ResponseModelBuilder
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
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildWhenChequeNumberExist()
                    } ,
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidData()
                    } ,
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidAcquireDepositNumber()
                    } ,
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildWhenChequeNumberExist()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rscode>CHQ-34</rscode>
  <transactioncode>{RandomGenerator.IntegerMaker.Get()}</transactioncode>
  <othervalues>
  <errormessage>{RandomGenerator.StringMaker.Get()}</errormessage>
  <responsetimemillis>{RandomGenerator.IntegerMaker.Get()}</responsetimemillis>
  <requestdatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestdatetime>
  <responsedatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responsedatetime>
</othervalues></com.fanap.business.deposit.valueobjects.GeneralVO>";

        }

        private static string BuildInvalidData()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rscode>CHQ-101</rscode>
  <transactioncode>{RandomGenerator.IntegerMaker.Get()}</transactioncode>
  <othervalues>
  <errormessage>{RandomGenerator.StringMaker.Get()}</errormessage>
  <responsetimemillis>{RandomGenerator.IntegerMaker.Get()}</responsetimemillis>
  <requestdatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestdatetime>
  <responsedatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responsedatetime>
</othervalues></com.fanap.business.deposit.valueobjects.GeneralVO>";

        }

        private static string BuildInvalidAcquireDepositNumber()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rscode>CHQ_9997</rscode>
  <transactioncode>{RandomGenerator.IntegerMaker.Get()}</transactioncode>
  <othervalues>
  <errormessage>{RandomGenerator.StringMaker.Get()}</errormessage>
  <responsetimemillis>{RandomGenerator.IntegerMaker.Get()}</responsetimemillis>
  <requestdatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestdatetime>
  <responsedatetime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responsedatetime>
</othervalues></com.fanap.business.deposit.valueobjects.GeneralVO>";

        }
        #endregion
    }
}
