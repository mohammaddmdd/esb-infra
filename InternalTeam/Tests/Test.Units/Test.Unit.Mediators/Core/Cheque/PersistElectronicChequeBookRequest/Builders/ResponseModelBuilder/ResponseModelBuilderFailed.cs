using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest.Builders.ResponseModelBuilder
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
                        RsCode = new[] { RsCodeResource.InvalidBranchCode.ToInt() },
                        RequestBody = BuildInvalidBranchCode()
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidSamCode.ToInt() },
                        RequestBody = BuildInvalidSamCode()
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SystemError.ToInt() },
                        RequestBody = BuildBussinessException()
                    },
                       new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.DatabaseError.ToInt() },
                        RequestBody = BuildSQLException()
                    } ,
                        new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildAnUnknowException()
                    }
                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidBranchCode()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                  <requestDateTime>1401/02/31-09:15.58.923</requestDateTime>
                  <rsCode>CHQ_305</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                   </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        private static string BuildInvalidSamCode()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                  <requestDateTime>1401/02/31-09:15.58.923</requestDateTime>
                  <rsCode>CHQ_306</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                   </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        private static string BuildBussinessException()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                  <requestDateTime>1401/02/31-09:15.58.923</requestDateTime>
                  <rsCode>CHQ_9997</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                        </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        private static string BuildSQLException()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                  <requestDateTime>1401/02/31-09:15.58.923</requestDateTime>
                  <rsCode>CHQ_9998</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                    </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        private static string BuildAnUnknowException()
        {
            return $@"<com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>
                  <requestDateTime>1401/02/31-09:15.58.923</requestDateTime>
                  <rsCode>CHQ_9999</rsCode>
                  <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                  <otherValues/>
                  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                  <responseTimeMillis>{RandomGenerator.IntegerMaker.Get()}</responseTimeMillis>
                  <requestDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</requestDateTime>
                  <responseDateTime>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}</responseDateTime>
                 </com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO>";
        }
        #endregion
    }
}

