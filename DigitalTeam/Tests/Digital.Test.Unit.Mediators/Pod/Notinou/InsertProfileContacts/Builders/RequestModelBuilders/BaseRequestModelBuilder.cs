using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models.InputRequestModel;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                Owner = true,
                PrimaryId = RandomGenerator.StringMaker.Get(),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                SecondaryId = RandomGenerator.StringMaker.Get(),
                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                EventId = RandomGenerator.LongMaker.Get(),
                EventCategory = RandomGenerator.StringMaker.Get(),
                Communications = new List<InputTestCommunications>()
                {
                    new InputTestCommunications
                    {
                        Email = RandomGenerator.StringMaker.Get(),
                        Mobile = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.LongMaker.Get()
                    }
                }
            };
        }
    }
}
