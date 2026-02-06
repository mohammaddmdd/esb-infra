using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Safteh.PublishRequestPromissory.Models;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.RequestModelBuilder
{
    public class RecipientCellphone : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.RecipientCellphone)}")
                    })),
                };
                return theoryData;
            }
        }
    }
}