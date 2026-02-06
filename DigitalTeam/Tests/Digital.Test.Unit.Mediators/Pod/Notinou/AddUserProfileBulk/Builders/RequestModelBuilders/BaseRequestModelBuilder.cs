using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Digital.Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {

            return new InputRequestTest()
            {
                UserProfileRequest = new List<InputUserProfileRequestTest>()
                {
                    new InputUserProfileRequestTest()
                    {
                        Owner = RandomGenerator.BoolMaker.Get(),
                        PrimaryId = RandomGenerator.StringMaker.Get(),
                        PrimaryIdType = RandomGenerator.StringMaker.Get(),
                        ContactInfo = new InputContactInfoTest()
                        {
                            Email = RandomGenerator.StringMaker.Get(),
                            Mobile = RandomGenerator.StringMaker.Get(),
                            SsoId = RandomGenerator.LongMaker.Get(),
                        },
                 EventCategories = new List<InputEventCategoriesTest>()
                    {
                        new InputEventCategoriesTest()
                        {
                            Name = RandomGenerator.StringMaker.Get(),
                            BusinessActivation = RandomGenerator.BoolMaker.Get(),
                            ContactInfo = new List<InputContactInfoTest>()
                            {
                                new InputContactInfoTest()
                                {
                                    Email = RandomGenerator.StringMaker.Get(),
                                    Mobile = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.LongMaker.Get(),
                                }
                            }
                        }
                    },
                Events = new List<InputEventsTest>()
                    {
                        new InputEventsTest()
                        {
                            BusinessActivation = RandomGenerator.BoolMaker.Get(),
                            EventId = RandomGenerator.LongMaker.Get(),
                            Conditions=new List<InputConditionsTest>()
                            {
                                new InputConditionsTest()
                                {
                                    Active = RandomGenerator.BoolMaker.Get(),
                                    ConditionId = RandomGenerator.IntegerMaker.Get(),
                                    ConditionStatement = new List<object> { "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09108890135\"}", "And", "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09108890135\"}" },
                                    ActionStatement = new List<object>() { "{ \"Action\": \"11\",\"Name\": \"test\",\"Type\": \"EMAIL\"}", "And", "{ \"Action\": \"44\",\"Name\": \"test\",\"Type\": \"EMAIL\"}" },
                                    TimeRestriction = new InputTimeRestrictionTest()
                                    {
                                        SendTime = "12:10:10",
                                        From = "14:00:00",
                                        To = "15:00:00",
                                    }
                                }
                            },
                            ContactInfo=new List<InputContactInfoTest>()
                            {
                                new InputContactInfoTest()
                                {
                                    Email = RandomGenerator.StringMaker.Get(),
                                    Mobile = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.LongMaker.Get(),
                                }
                            }
                        }

                    },
                ExtraInfo = new List<InputExtraInfoTest>()
                    {
                        new InputExtraInfoTest()
                        {
                            SecondaryId = RandomGenerator.StringMaker.Get(),
                            SecondaryIdType = RandomGenerator.StringMaker.Get(),
                            ContactInfo = new List<InputContactInfoTest>()
                            {
                                new InputContactInfoTest()
                                {
                                    Email = RandomGenerator.StringMaker.Get(),
                                    Mobile = RandomGenerator.StringMaker.Get(),
                                    SsoId = RandomGenerator.LongMaker.Get(),
                                }
                            },
                            EventCategories = new List<InputEventCategoriesTest>()
                            {
                                new InputEventCategoriesTest()
                                {
                                    Name = RandomGenerator.StringMaker.Get(),
                                    BusinessActivation = RandomGenerator.BoolMaker.Get(),
                                    ContactInfo = new List<InputContactInfoTest>()
                                    {
                                        new InputContactInfoTest()
                                        {
                                            Email = RandomGenerator.StringMaker.Get(),
                                            Mobile = RandomGenerator.StringMaker.Get(),
                                            SsoId = RandomGenerator.LongMaker.Get(),
                                        }
                                    }
                                }
                            },
                            Events = new List<InputEventsTest>()
                            {
                                new InputEventsTest()
                                {
                                    BusinessActivation = RandomGenerator.BoolMaker.Get(),
                                    EventId = RandomGenerator.LongMaker.Get(),
                                    Conditions=new List<InputConditionsTest>()
                                    {
                                        new InputConditionsTest()
                                        {
                                            Active = RandomGenerator.BoolMaker.Get(),
                                            ConditionId = RandomGenerator.IntegerMaker.Get(),
                                            ConditionStatement = new List<object> { "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09108890135\"}", "And", "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09159009090\"}" },
                                            ActionStatement =new List<object>()  { "{ \"Action\": \"11\",\"Name\": \"test\",\"Type\": \"EMAIL\"}", "And", "{ \"Action\": \"22\",\"Name\": \"test\",\"Type\": \"EMAIL\"}" },
                                            TimeRestriction = new InputTimeRestrictionTest()
                                            {
                                                SendTime = "12:10:10",
                                                From = "14:00:00",
                                                To = "15:00:00",
                                            }
                                        }
                                    },
                                    ContactInfo=new List<InputContactInfoTest>()
                                    {
                                        new InputContactInfoTest()
                                        {
                                            Email = RandomGenerator.StringMaker.Get(),
                                            Mobile = RandomGenerator.StringMaker.Get(),
                                            SsoId = RandomGenerator.LongMaker.Get(),
                                        }
                                    }
                                }
                            }
                        }
                     }
                    }
                }
            };
        }
    }
}
