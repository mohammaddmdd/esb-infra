using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.End.Builders.ResponseModelBuilder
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
        public InputTest GenerateRequestId
        {
            get
            {
                return new InputTest
                {
                    RequestBody = BuildRequestId()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {

            return @$"{{
    ""RsCode"": 1,
    ""IsSuccess"": true,
    ""Message"": ""{{RandomGenerator.StringMaker.Get()}}"",
       }}";
        }
        private static string BuildRequestId()
        {

            return @$"{{
    ""RequestId"": ""{RandomGenerator.StringMaker.Get()}"",
       }}";
        }
        private static string BuildInvalidDataResponse()
        {
            return @$"{{
    ""RsCode"": 0,
    ""IsSuccess"": false,
    ""Message"": ""{RandomGenerator.StringMaker.Get()}"",
     }}";
        }
        #endregion
    }
}

