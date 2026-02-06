using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels;
using Digital.Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.RequestModelBuilders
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
                                    ConditionStatement = new List<object> { "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09159009090\"}", "And", "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09159009090\"}" },
                                    ActionStatement = new List<object>() { "{ \"Action\": \"11\",\"Name\": \"tsta1\",\"Type\": \"EMAIL\"}", "And", "{ \"Action\": \"22\",\"Name\": \"tsta1\",\"Type\": \"EMAIL\"}" },
                                    TimeRestriction = new InputTimeRestrictionTest()
                                    {
                                        SendTime = "00:00:00",
                                        From = "00:00:00",
                                        To = "00:00:00",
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
                                            ConditionStatement = new List<object> { "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09159009090\"}", "And", "{\"field\": \"receiver\", \"opp\": \"contains\", \"val\": \"09159009090\"}" },
                                            ActionStatement =new List<object>()  { "{ \"Action\": \"11\",\"Name\": \"tsta1\",\"Type\": \"EMAIL\"}", "And", "{ \"Action\": \"22\",\"Name\": \"tsta1\",\"Type\": \"EMAIL\"}" },
                                            TimeRestriction = new InputTimeRestrictionTest()
                                            {
                                                SendTime = "00:00:00",
                                                From = "00:00:00",
                                                To = "00:00:00",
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
                        }
                    }
            };
        }
    }
}
