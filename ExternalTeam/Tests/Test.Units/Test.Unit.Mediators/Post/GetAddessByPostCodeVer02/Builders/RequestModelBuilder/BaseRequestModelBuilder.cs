using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        protected static InputRequestTest ValidModel { get; }
        public static TheoryData<InputTest> SuccessModel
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

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                ClientBatchID = RandomGenerator.IntegerMaker.Get(),
                Signature = RandomGenerator.StringMaker.Get(),
                PostCodes = new List<InputRequestPostCodeTest>()
                {
                    new InputRequestPostCodeTest()
                    {
                         ClientRowID = RandomGenerator.IntegerMaker.Get(),
                         PostCode = RandomGenerator.StringMaker.Get()
                    },
                    new InputRequestPostCodeTest()
                    {
                         ClientRowID = RandomGenerator.IntegerMaker.Get(),
                         PostCode = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
    }
}
