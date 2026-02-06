using System;
using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Internal.Pod.GetPublicKeyIssuer.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static GetPublicKeyResponse SuccessPublicKeyModel { get; }
        static BaseRequestModelBuilder()
        {
            SuccessPublicKeyModel = BuildSuccessModel();
        }


        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, new GetPublicKeyResponse() { IsSuccess = true }.ToJson())
                };

                return theoryData;
            }
        }

        private static GetPublicKeyResponse BuildSuccessModel() => new GetPublicKeyResponse() { IsSuccess = true };
    }
}
