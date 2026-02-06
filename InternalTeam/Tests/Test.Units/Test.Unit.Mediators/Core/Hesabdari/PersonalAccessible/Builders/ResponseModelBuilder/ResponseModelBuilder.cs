using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> InValidResponseModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildInValidModel()),

                    InputTest.Set(new [] { RsCodeResource.WrongUsernameOrPassword.ToSafeInt() }, BuildInValidTirdPartyModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullResponseSuccessResult
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullAccessibleUseCaseModel()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullAccessibleUseCaseMemberModel()),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyAccessibleUseCaseMemberModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullResponseUnSuccessResult
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildBaseNullSuccsessFullViewModel()),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, BuildBaseNullGeneralViewModel())
                };

                return theoryData;
            }
        }

        private static string BuildInValidTirdPartyModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>GE_01</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>9</responseTimeMillis>
                      <requestDateTime>1401/05/19-10:16.11.593</requestDateTime>
                      <responseDateTime>1401/05/19-10:16.11.602</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        public static string BuildBaseNullSuccsessFullViewModel()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO> 	<accessibleUseCaseServiceVOList> 		<com.fanap.business.management.valueobjects.SharedSystemOperationVO> 			<sequenceCode/> 			<name/> 			<subSystem/> 		</com.fanap.business.management.valueobjects.SharedSystemOperationVO> 	</accessibleUseCaseServiceVOList> 	<rsCode/> 	<transactionCode/> 	<otherValues/> 	<errorMessage/> 	<responseTimeMillis/> 	<requestDateTime/> 	<responseDateTime/> </com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
        }

        public static string BuildBaseNullGeneralViewModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO><rsCode/><transactionCode/><otherValues/><errorMessage/><responseTimeMillis/><requestDateTime/><responseDateTime/></com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        public static string BuildNullAccessibleUseCaseModel()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO> 	<accessibleUseCaseServiceVOList/> 	<rsCode>MA_01</rsCode> 	<transactionCode>-1</transactionCode> 	<otherValues/> 	<errorMessage></errorMessage> 	<responseTimeMillis>6459</responseTimeMillis> 	<requestDateTime>1401/05/18-10:04.32.551</requestDateTime> 	<responseDateTime>1401/05/18-10:04.39.010</responseDateTime> </com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>"; 
        }

        public static string BuildNullAccessibleUseCaseMemberModel()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO> 	<accessibleUseCaseServiceVOList> 		<com.fanap.business.management.valueobjects.SharedSystemOperationVO/> 	</accessibleUseCaseServiceVOList> 	<rsCode>MA_01</rsCode> 	<transactionCode>-1</transactionCode> 	<otherValues/> 	<errorMessage></errorMessage> 	<responseTimeMillis>6459</responseTimeMillis> 	<requestDateTime>1401/05/18-10:04.32.551</requestDateTime> 	<responseDateTime>1401/05/18-10:04.39.010</responseDateTime> </com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
        }

        public static string BuildEmptyAccessibleUseCaseMemberModel()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO> 	<accessibleUseCaseServiceVOList> 		<com.fanap.business.management.valueobjects.SharedSystemOperationVO> 			<sequenceCode/> 			<name/> 			<subSystem/> 		</com.fanap.business.management.valueobjects.SharedSystemOperationVO> 	</accessibleUseCaseServiceVOList> 	<rsCode>MA_01</rsCode> 	<transactionCode>-1</transactionCode> 	<otherValues/> 	<errorMessage></errorMessage> 	<responseTimeMillis>6459</responseTimeMillis> 	<requestDateTime>1401/05/18-10:04.32.551</requestDateTime> 	<responseDateTime>1401/05/18-10:04.39.010</responseDateTime> </com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
        }
    }
}
