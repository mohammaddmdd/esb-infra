using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Modiriat.PersonnelAccessibleUsecase.Builders.ResponseModelBuilder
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
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidPersonnelCode()
                    }
                };
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidPersonnelCode()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>
  <rsCode>MA_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>با ورودی مورد نظر در پایگاه داده اطلاعاتی وجود ندارد.
با ورودی مورد نظر در پایگاه داده اطلاعاتی وجود ندارد.</errorMessage>
  <responseTimeMillis>2737</responseTimeMillis>
  <requestDateTime>1401/03/31-10:50.00.153</requestDateTime>
  <responseDateTime>1401/03/31-10:50.02.890</responseDateTime>
</com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
        }
        #endregion
    }
}

