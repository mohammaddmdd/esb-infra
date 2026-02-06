using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static string UnsuccessWrongUsernameOrPasswordModel { get; }

        public static string ValidWithOtherValuesModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessWrongUsernameOrPasswordModel = BuildUnsuccessWrongUsernameOrPasswordModel();
            ValidWithOtherValuesModel = BuildValidWithOtherValuesModel();
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullUnSuccsessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildUnSuccessBaseNullModel())
                };

                return theoryData;
            }
        }

        private static string BuildUnsuccessWrongUsernameOrPasswordModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                    <rsCode>{CoreRsCodes.WrongUsernameOrPassword}</rsCode>
                    <transactionCode>""-1""</transactionCode>
                    <otherValues/>
                    <errorMessage>""کلمه کاربری یا رمز عبور اشتباه است.""</errorMessage>
                    <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                    <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                    <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }

        private static string BuildValidWithOtherValuesModel()
        {
            return $@"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>{CoreRsCodes.SuccessResult}</rsCode>
                      <transactionCode>{RandomGenerator.StringMaker.Get()}</transactionCode>
                       <otherValues>
                                <entry>
                                    <string>{RandomGenerator.StringMaker.Get()}</string>
                                    <null>{RandomGenerator.StringMaker.Get()}</null>
                                </entry>
                            </otherValues>
                      <errorMessage>{RandomGenerator.StringMaker.Get()}</errorMessage>
                      <responseTimeMillis>{RandomGenerator.StringMaker.Get()}</responseTimeMillis>
                      <requestDateTime>{RandomGenerator.StringMaker.Get()}</requestDateTime>
                      <responseDateTime>{RandomGenerator.StringMaker.Get()}</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}
