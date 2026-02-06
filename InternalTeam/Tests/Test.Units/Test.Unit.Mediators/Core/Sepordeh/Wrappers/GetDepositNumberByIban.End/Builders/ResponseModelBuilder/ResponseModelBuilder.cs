using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public InputTest InFlowValidData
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

        public InputTest InFlowInvalidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                    RequestBody = BuildInvalidDataResponse()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {

            return @"{
    ""RsCode"": 1,
    ""IsSuccess"": true,
    ""Message"": ""عمليات با موفقيت انجام شد"",
    ""ErrorList"": null,
    ""ResultData"": {
        ""ReferenceNumber"": ""164226645"",
        ""Count"": 0,
        ""Ott"": ""a55c3900e1612692"",
        ""PodAccount"": {
            ""FirstName"": ""الهام"",
            ""LastName"": ""برزگرشنگل"",
            ""UserId"": ""2920"",
            ""Sheba"": ""IR340570077700000000004001"",
            ""DepositNumber"": ""2920.805"",
            ""CardNumber"": ""5022298543143454"",
            ""CellphoneNumber"": ""09124409706"",
            ""NationalCode"": ""0453587429""
        }
    }
}";
        }

        private static string BuildInvalidDataResponse()
        {
            return @"{
    ""RsCode"": 3252,
    ""IsSuccess"": false,
    ""Message"": ""شی پیدا نشد"",
    ""ErrorList"": null,
    ""ResultData"": {
        ""ReferenceNumber"": ""5261602046"",
        ""Count"": 0,
        ""Ott"": ""39affe9757109e7c"",
        ""PodAccount"": null
    }
}";
        }
        #endregion
    }
}
