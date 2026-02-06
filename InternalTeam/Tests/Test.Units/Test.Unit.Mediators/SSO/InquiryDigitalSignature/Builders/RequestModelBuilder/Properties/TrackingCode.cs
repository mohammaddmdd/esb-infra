using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.SSO.InquiryDigitalSignature.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SSO.InquiryDigitalSignature.Builders.RequestModelBuilder.Properties
{
    public class TrackingCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.TrackingCode);
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(
                        new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                DestructionSetting.Set(propertyName, c => string.Empty)
                            }),
                        new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}
