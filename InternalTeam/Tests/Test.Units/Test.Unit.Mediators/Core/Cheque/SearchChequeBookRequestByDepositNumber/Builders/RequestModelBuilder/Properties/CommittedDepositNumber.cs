using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Models;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Builders.RequestModelBuilder.Properties
{
    public class CommittedDepositNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.CommittedDepositNumber);
                var theoryData = new TheoryData<InputTest>()
                {
                   InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}
