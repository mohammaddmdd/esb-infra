using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.SSO.SignInWithSign.Models;
using System.Net;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.SignInWithSign.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        private static Response BuildFailedModel()
        {
            return new Response
            {
                Error = RandomGenerator.StringMaker.Get(),
                ErrorDescription = RandomGenerator.StringMaker.Get()
            };
        }

        public static TheoryData<InputTest> FailedStatusCode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , ((int)HttpStatusCode.NotFound).ToSafeString()),
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , ((int)HttpStatusCode.Unauthorized).ToSafeString())
                };

                return theoryData;
            }
        }
    }
}