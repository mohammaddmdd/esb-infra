using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidData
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
            return $@"{{""TransactionDate"":""{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd-HH:mm:ss.sss")}"",
                        ""DocumentNumber"":""{RandomGenerator.StringMaker.Get()}"",
                        ""TransactionCode"":""{RandomGenerator.StringMaker.Get()}""}}";
        }
        #endregion
    }
}
