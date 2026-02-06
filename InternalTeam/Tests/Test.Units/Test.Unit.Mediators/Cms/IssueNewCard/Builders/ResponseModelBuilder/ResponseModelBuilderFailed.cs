using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.IssueNewCard.Builders.ResponseModelBuilder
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
                        RequestBody = BuildInvalidCustomerNumber()
                    }
                   ,new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidResponse()
                    }
                   ,new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidFeeDiscountAmount()
                    }
                   ,new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildBlockCustomerNumber()
                    }

                }
                    ;
                return theoryData;
            }
        }
        #region PrivateMethods
        private static string BuildInvalidCustomerNumber()
        {
            return $@"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>InvalidInputData)7)</rsCode>
                      <inputData></inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      </com.fanap.cms.service.valueobjects.ResponseVO>";
        }
        private static string BuildInvalidResponse()
        {
            return $@"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>BusinessException(3)</rsCode>
                      <inputData></inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      </com.fanap.cms.service.valueobjects.ResponseVO>";
        }
        private static string BuildInvalidFeeDiscountAmount()
        {
            return $@"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>InvalidFeeDiscountAmount(21)</rsCode>
                      <inputData></inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      </com.fanap.cms.service.valueobjects.ResponseVO>";
        }
        private static string BuildBlockCustomerNumber()
        {
            return $@"<com.fanap.cms.service.valueobjects.ResponseVO>
                      <rsCode>CustomerIsInBlackList(20)</rsCode>
                      <inputData></inputData>
                      <message>{RandomGenerator.StringMaker.Get()}</message>
                      </com.fanap.cms.service.valueobjects.ResponseVO>";
        }
        #endregion
    }
}

