using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.PodDgt.AsreDadeGetToken.Builders.TokenModelBuilder
{
    public class ValidTokenModel
    {
        public static ResponseAuthorization ValidModel { get; }
        static ValidTokenModel()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseAuthorization BuildValidModel()
        {
            return new ResponseAuthorization()
            {
                AccessToken = $"Bearer{RandomGenerator.StringMaker.Get()}",
                TokenType = RandomGenerator.StringMaker.Get(),
                ExpirationTime = RandomGenerator.IntegerMaker.Get(0,86400),
            };
        }
    }
}
