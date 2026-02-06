using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Builders.ResponseModelBuilder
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
            return $@"[{{""TransactionDate"":""{RandomGenerator.DateTimeMaker.GetMiladi()}"", 
                ""TransactionCode"":""{RandomGenerator.StringMaker.Get()}"",
                ""TransactionStatus"":""1"",
                ""DocumentNumber"":""{RandomGenerator.StringMaker.Get()}"",
                ""TransactionKind"":""{RandomGenerator.IntegerMaker.Get(10004,10007)}""}}]";
             }
        #endregion
    }
}
