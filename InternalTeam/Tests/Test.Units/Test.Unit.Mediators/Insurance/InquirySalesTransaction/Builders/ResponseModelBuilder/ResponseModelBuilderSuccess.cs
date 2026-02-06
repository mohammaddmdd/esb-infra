using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Insurance.InquirySalesTransaction.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public  InputTest OutFlowValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

      

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"[{{
""State"": 1,
""TransactionDate"": ""{RandomGenerator.StringMaker.Get()}"",
 ""ResponseBody"": ""{RandomGenerator.StringMaker.Get()}""}}]";
        }
  
        #endregion
    }
}
