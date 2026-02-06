using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Builders.RequestModelBuilder.Properties
{
    public class GuaranteePercent : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.GuaranteePercent);
                var theoryData = new TheoryData<InputTest>()
                {

                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>"[200,300]")
                    }),new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}