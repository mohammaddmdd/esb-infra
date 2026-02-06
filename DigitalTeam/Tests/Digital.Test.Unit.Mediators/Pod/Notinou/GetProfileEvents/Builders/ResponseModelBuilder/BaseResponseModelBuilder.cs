using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using System.Collections.Generic;
namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidSuccessfulModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidSuccessfulModel = BuildSuccessfulModel();
        }

        private static Response BuildSuccessfulModel()
        {
            return new Response()
            {
                HasError = false,
                ErrorCode = "0",
                Price = RandomGenerator.DecimalMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
                ErrorDescription = null,
                TrackerId = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                Content = new List<ResponseContent>()
                {
                    new ResponseContent()
                    {
                        Description=RandomGenerator.StringMaker.Get(),
                        EventId=RandomGenerator.LongMaker.Get(),
                        EventName = RandomGenerator.StringMaker.Get(),
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        ProfileCount = RandomGenerator.LongMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                        Profiles = new List<ResponseProfile>
                        {
                            new ResponseProfile()
                            {
                                Conditions = new List<ResponseCondition>()
                                {
                                    new ResponseCondition()
                                    {
                                        Active=RandomGenerator.BoolMaker.Get(),
                                        ConditionId=RandomGenerator.LongMaker.Get(),
                                        Customized = RandomGenerator.BoolMaker.Get(),
                                        Original = RandomGenerator.BoolMaker.Get(),
                                        OriginId = RandomGenerator.LongMaker.Get(),
                                        Priority = RandomGenerator.LongMaker.Get(),
                                        ActionStatement = new List<object>()
                                        {
                                            new ResponseActionStatement()
                                            {
                                                Action = RandomGenerator.StringMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get(),
                                                PType = RandomGenerator.StringMaker.Get(),
                                                Type = RandomGenerator.StringMaker.Get(),
                                            },
                                            "OR",
                                            new ResponseActionStatement()

                                            {
                                                Action = RandomGenerator.StringMaker.Get(),
                                                Name = RandomGenerator.StringMaker.Get(),
                                                PType = RandomGenerator.StringMaker.Get(),
                                                Type = RandomGenerator.StringMaker.Get(),
                                            }
                                        },
                                        ConditionStatement= new List<object>()
                                        {
                                            new ResponseConditionStatement
                                            {
                                                Field = RandomGenerator.StringMaker.Get(),
                                                Opp =RandomGenerator.StringMaker.Get(),
                                                Pfield = RandomGenerator.StringMaker.Get(),
                                                Popp = RandomGenerator.StringMaker.Get(),
                                                Val = RandomGenerator.StringMaker.Get(),
                                            },
                                            "And",
                                                new ResponseConditionStatement
                                            {
                                                Field = RandomGenerator.StringMaker.Get(),
                                                Opp =RandomGenerator.StringMaker.Get(),
                                                Pfield = RandomGenerator.StringMaker.Get(),
                                                Popp = RandomGenerator.StringMaker.Get(),
                                                Val = RandomGenerator.StringMaker.Get(),
                                            },
                                        },
                                        TimeRestriction = new ResponseTimeRestriction()
                                        {
                                            From = RandomGenerator.StringMaker.Get(),
                                            SendTime = RandomGenerator.StringMaker.Get(),
                                            To = RandomGenerator.StringMaker.Get(),
                                        }
                                    }
                                },
                                InsertTime = RandomGenerator.LongMaker.Get() ,
                                PrimaryId = RandomGenerator.StringMaker.Get(),
                                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                                SecondaryId = RandomGenerator.StringMaker.Get(),
                                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                            }
                        }
                    },
                }
            };
        }
        
        internal static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                ErrorCode = "0",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                TrackerId = null,
                Status = RandomGenerator.LongMaker.Get(),
                Content = new List<ResponseContent>()
                {
                    new ResponseContent()
                    {
                        Description=null,
                        EventId=null,
                        EventName = null,
                        InsertTimestamp = null,
                        ProfileCount = null,
                        UpdateTimestamp = null,
                        Profiles = new List<ResponseProfile>
                        {
                            new ResponseProfile()
                            {
                                Conditions = new List<ResponseCondition>()
                                {
                                    new ResponseCondition()
                                    {
                                        Active=null,
                                        ConditionId=null,
                                        Customized = null,
                                        Original = null,
                                        OriginId = null,
                                        Priority = null,
                                        ActionStatement = new List<object>()
                                        {
                                            new ResponseActionStatement()
                                            {
                                                Action = null,
                                                Name = null,
                                                PType = null,
                                                Type = null,
                                            },
                                            new ResponseActionStatement()

                                            {
                                                Action = null,
                                                Name = null,
                                                PType = null,
                                                Type = null,
                                            }
                                        },
                                        ConditionStatement= new List<object>()
                                        {
                                            new ResponseConditionStatement
                                            {
                                                Field = null,
                                                Opp =null,
                                                Pfield = null,
                                                Popp = null,
                                                Val = null,
                                            },
                                                new ResponseConditionStatement
                                            {
                                                Field = null,
                                                Opp =null,
                                                Pfield = null,
                                                Popp = null,
                                                Val = null,
                                            },
                                        },
                                        TimeRestriction = new ResponseTimeRestriction()
                                        {
                                            From = null,
                                            SendTime = null,
                                            To = null,
                                        }
                                    }
                                },
                                InsertTime = null ,
                                PrimaryId = null,
                                PrimaryIdType = null,
                                SecondaryId = null,
                                SecondaryIdType = null,
                            }
                        }
                    },
                }
            };
        }
    }
}
