using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest.Builders.RequestModelBuilder
{
    public class AccountOwners : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    //InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set("BookRequest.AccountOwners",c => RandomGenerator.ListMaker.GetString(0))
                    //})),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("BookRequest.AccountOwners",c => RandomGenerator.ListMaker.GetString(18,2))
                    })),

                     InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("BookRequest.AccountOwners",c => RandomGenerator.ListMaker.GetString(14,2))
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("BookRequest.AccountOwners")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("BookRequest.AccountOwners",c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}
