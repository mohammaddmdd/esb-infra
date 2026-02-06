using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Conditions = new List<InputCondition>()
                {
                    new InputCondition

                {
                    ActionStatement = new List<object>()
                    {
                        new InputActionStatement
                        {
                                 Action = RandomGenerator.StringMaker.Get(),
                                 Name = RandomGenerator.StringMaker.Get(),
                                 Type=RandomGenerator.StringMaker.Get()
                        },
                        "And",
                        new InputActionStatement
                        {
                                 Action = RandomGenerator.StringMaker.Get(),
                                 Name = RandomGenerator.StringMaker.Get(),
                                 Type=RandomGenerator.StringMaker.Get()
                        },

                    },
                    Active = true,
                    ConditionId= RandomGenerator.LongMaker.Get(),
                    ConditionStatement = new List<object>()
                    {
                        new InputConditionStatementModel
                        {
                            Field = RandomGenerator.StringMaker.Get(),
                            Opp = RandomGenerator.StringMaker.Get(),
                            Val = RandomGenerator.StringMaker.Get()
                        },
                        "AND",
                        new InputConditionStatementModel

                        {
                            Field = RandomGenerator.StringMaker.Get(),
                            Opp = RandomGenerator.StringMaker.Get(),
                            Val = RandomGenerator.StringMaker.Get()
                        },
                    },
                    TimeRestriction = new InputTimeRestriction()
                    {
                       From = RandomGenerator.StringMaker.Get(),
                       SendTime = RandomGenerator.StringMaker.Get(),
                       To = RandomGenerator.StringMaker.Get()
                    }
                    }

                },
                EventId = RandomGenerator.LongMaker.Get(),
                Owner = true,
                PrimaryId = RandomGenerator.StringMaker.Get(),
                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                SecondaryId = RandomGenerator.StringMaker.Get(),
                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                Email = RandomGenerator.StringMaker.Get(),
                Mobile = RandomGenerator.ListMaker.GetString()

            };
        }
    }
}
