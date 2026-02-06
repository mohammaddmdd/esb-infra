using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.RequestModelBuilder.Properties
{
    public class SignatureTest : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidData
        {
            get
            {
                var propertyPath = nameof(InputRequestTest.Signature);

                var theoryData = new TheoryData<InputTest>()
                    {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath)
                    }),new[] { propertyPath }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c => null)
                    }),new[] { propertyPath }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c => string.Empty)
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }

    }
}
