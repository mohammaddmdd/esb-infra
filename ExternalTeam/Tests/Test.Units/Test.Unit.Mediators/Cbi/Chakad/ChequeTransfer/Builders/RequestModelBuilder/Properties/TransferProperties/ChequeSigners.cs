using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.TransferProperties
{
    internal class ChequeSigners : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = "transfer.signers";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),
                    new []{ "transfer.Signers" }
                    ),
                };

                return theoryData;
            }
        }
    }
}
