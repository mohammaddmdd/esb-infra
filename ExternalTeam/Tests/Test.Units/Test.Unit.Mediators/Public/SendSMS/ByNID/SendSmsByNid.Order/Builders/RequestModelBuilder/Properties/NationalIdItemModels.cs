using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Builders.RequestModelBuilder.Properties
{
    public class NationalIdItem: BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var propertyPath = "NationalId";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>new List<string>{ "" })
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }
    }
}
