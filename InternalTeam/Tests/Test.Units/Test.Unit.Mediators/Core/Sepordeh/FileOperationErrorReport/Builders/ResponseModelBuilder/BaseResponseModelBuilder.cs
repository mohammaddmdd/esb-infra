using Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static string SuccessModel { get; set; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
        }

        private static string BuildSuccessModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <identifier>{RandomGenerator.StringMaker.Get()}</identifier>
                        <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
                        <startDateTime>{RandomGenerator.StringMaker.Get()}</startDateTime>
                        <fileErrorContent>{RandomGenerator.StringMaker.GetBase64String()}</fileErrorContent>
                        <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                        <transactionCode>{RandomGenerator.IntegerMaker.Get()}</transactionCode>
                        <otherValues/>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                        <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                        <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }

        protected static string BuildSuccessBaseNullModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>
                        <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                     </com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO>";
        }
    }
}
