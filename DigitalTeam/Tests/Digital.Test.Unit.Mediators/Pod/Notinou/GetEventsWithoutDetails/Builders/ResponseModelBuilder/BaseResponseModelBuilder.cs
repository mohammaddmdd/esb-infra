using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models.ResultModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest ValidModel { get; }

        public static ResponseTest ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        public static ResponseTest BuildValidModel()
        {
            return new ResponseTest()
            {
                ErrorCode = "0",
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                HasError = false,
                Content = new List<ResponseContentTest>()
                {
                    new ResponseContentTest()
                    {
                        Active = RandomGenerator.BoolMaker.Get(),
                        Id = RandomGenerator.LongMaker.Get(),
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                        Categories = new List<ResponseCategoryTest>()
                        {
                            new ResponseCategoryTest
                            {
                                Active = RandomGenerator.BoolMaker.Get(),
                                DisplayName = RandomGenerator.StringMaker.Get(),
                                Id = RandomGenerator.LongMaker.Get(),
                                InsertTimestamp = RandomGenerator.LongMaker.Get(),
                                Name = RandomGenerator.StringMaker.Get(),
                                OwnerId =RandomGenerator.LongMaker.Get(),
                                UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                                UserDefined = RandomGenerator.BoolMaker.Get(),
                            }
                        },
                        Profiles = new List<ResponseProfileTest>()
                        {
                            new ResponseProfileTest()
                            {
                                UpdateTimestamp= RandomGenerator.LongMaker.Get(),
                                BusinessActivation = RandomGenerator.BoolMaker.Get(),
                                Id= RandomGenerator.LongMaker.Get(),
                                InsertTimestamp= RandomGenerator.LongMaker.Get(),
                                PrimaryId = RandomGenerator.StringMaker.Get(),
                                PrimaryIdType = RandomGenerator.StringMaker.Get(),
                                SecondaryId = RandomGenerator.StringMaker.Get(),
                                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                                ContactInfo = new List<ResponseContactInfoTest>()
                                 {
                                     new ResponseContactInfoTest()
                                     {
                                         Email = RandomGenerator.StringMaker.Get(),
                                         Id = RandomGenerator.LongMaker.Get(),
                                         Inherited = RandomGenerator.BoolMaker.Get(),
                                         InsertTimestamp = RandomGenerator.LongMaker.Get(),
                                         Mobile = RandomGenerator.StringMaker.Get(),
                                         OriginLevel = RandomGenerator.StringMaker.Get(),
                                         SsoId = RandomGenerator.LongMaker.Get(),
                                         UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                                     }
                                 },

                            }

                        },

                    }
                },
                Price = RandomGenerator.DecimalMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
            };
        }

        public static ResponseTest BuildBaseNullModel()
        {
            return new ResponseTest()
            {
                ErrorCode = "0",
                ErrorDescription = null,
                HasError = false,
                Content = new List<ResponseContentTest>()
                {
                    new ResponseContentTest()
                    {
                        Active = null,
                        Id = null,
                        InsertTimestamp = null,
                        Name = null,
                        UpdateTimestamp = null,
                        Categories = new List<ResponseCategoryTest>()
                        {
                            new ResponseCategoryTest
                            {
                                Active = null,
                                DisplayName = null,
                                Id = null,
                                InsertTimestamp = null,
                                Name = null,
                                OwnerId =null,
                                UpdateTimestamp = null,
                                UserDefined = null,
                            }
                        },
                        Profiles = new List<ResponseProfileTest>()
                        {
                            new ResponseProfileTest()
                            {
                                UpdateTimestamp= null,
                                BusinessActivation = null,
                                Id= null,
                                InsertTimestamp= null,
                                PrimaryId = null,
                                PrimaryIdType = null,
                                SecondaryId = null,
                                SecondaryIdType = null,
                                ContactInfo = new List<ResponseContactInfoTest>()
                                 {
                                     new ResponseContactInfoTest()
                                     {
                                         Email = null,
                                         Id = null,
                                         Inherited = null,
                                         InsertTimestamp = null,
                                         Mobile = null,
                                         OriginLevel = null,
                                         SsoId = null,
                                         UpdateTimestamp = null,
                                     }
                                 },

                            }

                        },

                    }
                },
                Price = null,
                ReferenceId = null,
                Status = null,
                TotalCount = null,
            };
        }
    }
}
