using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResponseModels;
using Digital.Test.Unit.Shared.Generators;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessModel { get; set; }

        static BaseResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
        }

        internal static ResponseTest BuildSuccessModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Price = RandomGenerator.DecimalMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
                ErrorDescription = null,
                ReferenceId = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                Content = new List<ResponseContentTest>()
                {
                    new ResponseContentTest()
                    {
                        PrimaryId = RandomGenerator.StringMaker.Get(),
                        PrimaryIdType = RandomGenerator.StringMaker.Get(),
                        SecondaryId = RandomGenerator.StringMaker.Get(),
                        SecondaryIdType = RandomGenerator.StringMaker.Get(),
                        ContactInfo = new List<ResponseContactInfoTest>()
                        {
                            new ResponseContactInfoTest()
                            {
                                Id = RandomGenerator.LongMaker.Get(),
                                Email = RandomGenerator.StringMaker.Get(),
                                Inherited = RandomGenerator.BoolMaker.Get(),
                                InsertTimestamp = RandomGenerator.LongMaker.Get(),
                                Mobile = RandomGenerator.StringMaker.Get(),
                                OriginLevel = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.LongMaker.Get(),
                                UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                            }
                        }
                    },
                }
            };
        }

        protected static ResponseTest BuildSuccessBaseNullModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                ReferenceId = null,
                Status = RandomGenerator.LongMaker.Get(),
                Content = new List<ResponseContentTest>()
                {
                    new ResponseContentTest()
                    {
                        PrimaryId = null,
                        PrimaryIdType = null,
                        SecondaryId = null,
                        SecondaryIdType = null,
                        ContactInfo = new List<ResponseContactInfoTest>()
                        {
                            new ResponseContactInfoTest()
                            {
                                Id = null,
                                Email = null,
                                Inherited = null,
                                InsertTimestamp = null,
                                Mobile = null,
                                OriginLevel = null,
                                SsoId = null,
                                UpdateTimestamp = null,
                            }
                        }
                    },
                }
            };
        }
    }
}
