using Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Builders.ResponseModelBuilders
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
            return $@"<com.fanap.business.deposit.service.valueobjects.TaskItemInfoDTO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                          <transactionCode>""-1""</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                          <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                          <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                          <useCaseName>{RandomGenerator.StringMaker.Get()}</useCaseName>
                          <creationDateAndTime>{RandomGenerator.StringMaker.Get()}</creationDateAndTime>
                          <userFullName>{RandomGenerator.StringMaker.Get()}</userFullName>
                          <todoTaskCount>{RandomGenerator.StringMaker.Get()}</todoTaskCount>
                          <runningTaskCount>{RandomGenerator.StringMaker.Get()}</runningTaskCount>
                          <inQueueTaskCount>{RandomGenerator.StringMaker.Get()}</inQueueTaskCount>
                          <canceledTaskCount>{RandomGenerator.StringMaker.Get()}</canceledTaskCount>
                          <failTaskCount>{RandomGenerator.StringMaker.Get()}</failTaskCount>
                          <doneTaskCount>{RandomGenerator.StringMaker.Get()}</doneTaskCount>
                          <totalTaskCount>{RandomGenerator.StringMaker.Get()}</totalTaskCount>
                          <fileStatus>{RandomGenerator.StringMaker.Get()}</fileStatus>
                      </com.fanap.business.deposit.service.valueobjects.TaskItemInfoDTO>";
        }

        protected static string BuildSuccessFullNullModel()
        {
            return $@"<com.fanap.business.deposit.service.valueobjects.TaskItemInfoDTO>
                          <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      </com.fanap.business.deposit.service.valueobjects.TaskItemInfoDTO>";
        }
    }
}