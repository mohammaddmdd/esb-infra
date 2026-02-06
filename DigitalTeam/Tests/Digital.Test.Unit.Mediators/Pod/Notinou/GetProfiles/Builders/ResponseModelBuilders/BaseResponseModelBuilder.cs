using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;
using Digital.Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessModel { get; set; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
        }

        private static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success,
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Price = RandomGenerator.DecimalMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Content = new List<ResponseContentTest>
                {
                    new ResponseContentTest
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                        PrimaryId = RandomGenerator.StringMaker.Get(),
                        PrimaryIdType = RandomGenerator.StringMaker.Get(),
                        SecondaryProfileCount = RandomGenerator.LongMaker.Get(),
                        SecondaryProfiles =new List<ResponseSecondaryProfilesTest>
                        {
                            new ResponseSecondaryProfilesTest
                            {
                                UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                                InsertTimestamp = RandomGenerator.LongMaker.Get(),
                                SecondaryId = RandomGenerator.StringMaker.Get(),
                                SecondaryIdType = RandomGenerator.StringMaker.Get()
                            }
                        }
                    }
                }
            };
        }

        protected static ResponseTest BuildSuccessBaseNullModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success,
                ErrorDescription = null,
                Price = null,
                Status = null,
                TotalCount = null,
                ReferenceId = null,
                TrackerId = null,
                Content = new List<ResponseContentTest>
                {
                    new ResponseContentTest
                    {
                        Id = null,
                        InsertTimestamp = null,
                        UpdateTimestamp = null,
                        PrimaryId = null,
                        PrimaryIdType = null,
                        SecondaryProfileCount = null,
                        SecondaryProfiles = new List<ResponseSecondaryProfilesTest>
                        {
                            new ResponseSecondaryProfilesTest
                            {
                                UpdateTimestamp = null,
                                InsertTimestamp = null,
                                SecondaryId = null,
                                SecondaryIdType = null
                            }
                        }
                    }
                }
            };
        }
    }
}