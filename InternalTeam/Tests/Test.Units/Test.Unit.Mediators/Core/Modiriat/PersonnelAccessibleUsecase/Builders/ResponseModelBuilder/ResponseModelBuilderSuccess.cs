using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Modiriat.PersonnelAccessibleUsecase.Builders.ResponseModelBuilder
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
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>
                      <accessibleUseCaseServiceVOList>
                        <com.fanap.business.management.valueobjects.SharedSystemOperationVO>
                          <sequenceCode>{RandomGenerator.StringMaker.Get()}</sequenceCode>
                          <name>{RandomGenerator.StringMaker.Get()}</name>
                        </com.fanap.business.management.valueobjects.SharedSystemOperationVO>
                        <com.fanap.business.management.valueobjects.SharedSystemOperationVO>
                          <sequenceCode>{RandomGenerator.StringMaker.Get()}</sequenceCode>
                          <name>{RandomGenerator.StringMaker.Get()}</name>
                        </com.fanap.business.management.valueobjects.SharedSystemOperationVO>
                      </accessibleUseCaseServiceVOList>
                      <rsCode>MA_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage></errorMessage>
                      <responseTimeMillis>9624</responseTimeMillis>
                      <requestDateTime>1401/03/31-10:48.03.161</requestDateTime>
                      <responseDateTime>1401/03/31-10:48.12.785</responseDateTime>
                    </com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
             }
        #endregion
    }
}
