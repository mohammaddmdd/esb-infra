using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels;
using System.Collections.Generic;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                Content = new List<ResponseUserProfileWithSecondaryList>()
                {
                    new ResponseUserProfileWithSecondaryList()
                    {
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        PrimaryId = RandomGenerator.StringMaker.Get(),
                        PrimaryIdType = RandomGenerator.StringMaker.Get(),
                        SecondaryProfileCount = RandomGenerator.LongMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                        Email = RandomGenerator.StringMaker.Get(),
                        Mobile = RandomGenerator.ListMaker.GetString(1),
                        SecondaryProfiles = new List<ResponseSecondaryProfile>()
                        {
                            new ResponseSecondaryProfile()
                            {
                                InsertTimestamp = RandomGenerator.LongMaker.Get(),
                                UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                                SecondaryId = RandomGenerator.StringMaker.Get(),
                                SecondaryIdType = RandomGenerator.StringMaker.Get(),
                                Email = RandomGenerator.StringMaker.Get(),
                                Mobile = RandomGenerator.ListMaker.GetString(1),
                            }
                        }
                    }
                },
                TotalCount = 1,
                Price = 0
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                ErrorDescription = null,
                Status = null,
                TrackerId = null,
                ErrorCode = "0",
                HasError = false,
                Content = new List<ResponseUserProfileWithSecondaryList>()
                {
                    new ResponseUserProfileWithSecondaryList()
                    {
                        InsertTimestamp = null,
                        PrimaryId = null,
                        PrimaryIdType = null,
                        SecondaryProfileCount = null,
                        UpdateTimestamp = null,
                        Email = null,
                        Mobile = new List<string>(){ null },
                        SecondaryProfiles = new List<ResponseSecondaryProfile>()
                        {
                            new ResponseSecondaryProfile()
                            {
                                InsertTimestamp = null,
                                UpdateTimestamp = null,
                                SecondaryId = null,
                                SecondaryIdType = null,
                                Email = null,
                                Mobile = new List<string>(){ null },
                            }
                        }
                    }
                },
                TotalCount = 1,
                Price = 0
            };

        }
    }
}
