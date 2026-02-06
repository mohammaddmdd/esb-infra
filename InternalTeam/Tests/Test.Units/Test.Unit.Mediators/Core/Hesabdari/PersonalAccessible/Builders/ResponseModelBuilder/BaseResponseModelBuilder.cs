using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.ResponseModelBuilder
{
    public  abstract class BaseResponseModelBuilder
    {
        public static string ValidResponseModel { get; private set; }
        static BaseResponseModelBuilder()
        {
            ValidResponseModel = BuildValidModel();
        }

        internal static string BuildValidModel()
        {
            return $@"<com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>
						<accessibleUseCaseServiceVOList>
							<com.fanap.business.management.valueobjects.SharedSystemOperationVO>
								<sequenceCode>withdraw-from-deposit-without-customer-relation-validation</sequenceCode>
								<name>{RandomGenerator.StringMaker.Get()}</name>
								<subSystem>{RandomGenerator.StringMaker.Get()}</subSystem>
							</com.fanap.business.management.valueobjects.SharedSystemOperationVO>
							<com.fanap.business.management.valueobjects.SharedSystemOperationVO>
								<sequenceCode>loan-types-with-out-move-to-demands-config</sequenceCode>
								<name>{RandomGenerator.StringMaker.Get()}</name>
								<subSystem>{RandomGenerator.StringMaker.Get()}</subSystem>
							</com.fanap.business.management.valueobjects.SharedSystemOperationVO>
						</accessibleUseCaseServiceVOList>
						<rsCode>MA_01</rsCode>
						<transactionCode>-1</transactionCode>
						<otherValues>
							<entry>
								<string>{RandomGenerator.StringMaker.Get()}</string>
								<null>{RandomGenerator.StringMaker.Get()}</null>
							</entry>
						</otherValues>
						<errorMessage></errorMessage>
						<responseTimeMillis>6459</responseTimeMillis>
						<requestDateTime>1401/05/18-10:04.32.551</requestDateTime>
						<responseDateTime>1401/05/18-10:04.39.010</responseDateTime>
					</com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO>";
		}

		internal static string BuildInValidModel()
		{
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
					  <rsCode>{RandomGenerator.StringMaker.Get()}</rsCode>
					  <transactionCode>-1</transactionCode>
					  <otherValues/>
					  <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
					  <responseTimeMillis>9</responseTimeMillis>
					  <requestDateTime>1401/05/04-11:59.58.401</requestDateTime>
					  <responseDateTime>1401/05/04-11:59.58.410</responseDateTime>
					</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}
