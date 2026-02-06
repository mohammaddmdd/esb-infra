using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using System.Collections.Generic;
using System.Text;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.RequestModelBuilders
{
    public class BaseRequestModelBuilder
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
                Email = "someAddress@somewhere.com",
                Mobile = "09123782684",
                Owner = true,
                PrimaryId = "1234565",
                PrimaryIdType = "SSO_ID",
                SsoId = RandomGenerator.LongMaker.Get(),
                //these are not used in this mediator 
                //ExtraInfo = new List<ExtraInfo>()
                //{
                //    new ExtraInfo()
                //    {
                //        Email=$"{RandomGenerator.StringMaker.Get()}@{RandomGenerator.StringMaker.Get()}.com",
                //        Mobiles=new List<string>() { RandomGenerator.StringMaker.Get() },
                //        SecondaryId=RandomGenerator.StringMaker.Get(),
                //        SecondaryIdType=RandomGenerator.StringMaker.Get(),
                //        Events = new List<InputEvent>()
                //        {
                //            new InputEvent()
                //            {
                //                EventId = RandomGenerator.IntegerMaker.Get(),
                //                BusinessActivation = true,
                //                Conditions=new List<Condition>()
                //                {
                //                    new Condition()
                //                    {
                //                        ConditionId=RandomGenerator.LongMaker.Get(),
                //                        Active=true,
                //                        TimeRestriction = new TimeRestriction()
                //                        {
                //                            From=RandomGenerator.StringMaker.Get(),
                //                            SendTime=RandomGenerator.StringMaker.Get(),
                //                            To=RandomGenerator.StringMaker.Get(),
                //                        },
                //                        ActionStatements=new List<object>(){ "{ 'Action': '11','Name': 'tsta1','Type': 'EMAIL'}", "And", "{ 'Action': '22','Name': 'tsta1','Type': 'EMAIL'}" },
                //                        ConditionStatements = new List<ConditionStatement>()
                //                        {
                //                            new ConditionStatement()
                //                            {
                //                                Field = RandomGenerator.StringMaker.Get(),
                //                                Opp = RandomGenerator.StringMaker.Get(),
                //                                Val = RandomGenerator.StringMaker.Get()
                //                            },
                //                        },
                //                    }
                //                }
                //            }
                //        }
                //    }
                //},
                //Events = new List<InputEvent>()
                //{
                //    new InputEvent()
                //    {
                //        EventId = RandomGenerator.IntegerMaker.Get(),
                //        BusinessActivation = true,
                //        Conditions=new List<Condition>()
                //        {
                //            new Condition()
                //            {
                //                ConditionId=RandomGenerator.LongMaker.Get(),
                //                Active=true,
                //                TimeRestriction = new TimeRestriction()
                //                {
                //                    From=RandomGenerator.StringMaker.Get(),
                //                    SendTime=RandomGenerator.StringMaker.Get(),
                //                    To=RandomGenerator.StringMaker.Get(),
                //                },
                //                ActionStatements=new List<object>(){ "{ 'Action': '11','Name': 'tsta1','Type': 'EMAIL'}", "And", "{ 'Action': '22','Name': 'tsta1','Type': 'EMAIL'}" },
                //                ConditionStatements = new List<ConditionStatement>()
                //                {
                //                    new ConditionStatement()
                //                    {
                //                        Field = RandomGenerator.StringMaker.Get(),
                //                        Opp = RandomGenerator.StringMaker.Get(),
                //                        Val = RandomGenerator.StringMaker.Get()
                //                    },
                //                },
                //            }
                //        }
                //    }
                //}
            };
        }
    }
}
