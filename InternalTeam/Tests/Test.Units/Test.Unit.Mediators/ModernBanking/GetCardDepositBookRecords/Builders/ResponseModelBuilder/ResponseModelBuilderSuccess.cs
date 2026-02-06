using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.ResponseModelBuilder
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
            return $@"[
  {{
    ""id"": ""{RandomGenerator.IntegerMaker.Get()}"",
    ""type"": ""{RandomGenerator.StringMaker.Get()}"",
    ""dataName"": ""{RandomGenerator.StringMaker.Get()}"",
    ""dataNumber"": ""{RandomGenerator.StringMaker.Get()}"",
    ""extraInfo"": [],
    ""mbSubSystem"": ""{RandomGenerator.IntegerMaker.Get(1,5)}"",
    ""isDefault"": ""{RandomGenerator.BoolMaker.Get()}"",
    ""isFavorite"": ""{RandomGenerator.BoolMaker.Get()}"",
    ""isSource"": ""{RandomGenerator.BoolMaker.Get()}""
  }}
]";
        }
        #endregion
    }
}