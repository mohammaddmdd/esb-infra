using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Ex.Pod.UsersIdentity.Models;
using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.UsersIdentity.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        private static Response ValidSuccessModel { get; }
        private static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Active = RandomGenerator.BoolMaker.Get(),
                BirthDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                ClientMetadata = RandomGenerator.StringMaker.Get(),
                CreatorId = RandomGenerator.LongMaker.Get(),
                Email = RandomGenerator.StringMaker.Get(),
                EmailPending = RandomGenerator.StringMaker.Get(),
                EmailSystem = RandomGenerator.StringMaker.Get(),
                EmailVerified = RandomGenerator.BoolMaker.Get(),
                ExchangeCode = RandomGenerator.StringMaker.Get(),
                ExchangeCodeVerified = RandomGenerator.BoolMaker.Get(),
                FamilyName = RandomGenerator.StringMaker.Get(),
                ForeignCode = RandomGenerator.StringMaker.Get(),
                ForeignCodeVerified = RandomGenerator.BoolMaker.Get(),
                GivenName = RandomGenerator.StringMaker.Get(),
                HasPassword = RandomGenerator.BoolMaker.Get(),
                Id = RandomGenerator.LongMaker.Get(),
                LegalInfo = new ResponseLegalInfo()
                {
                    AncestorName = RandomGenerator.StringMaker.Get(),
                    BirthDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    BirthPlaceCountry = RandomGenerator.StringMaker.Get(),
                    BookNo = RandomGenerator.LongMaker.Get(),
                    BookRow = RandomGenerator.LongMaker.Get(),
                    CityOfBirth = RandomGenerator.StringMaker.Get(),
                    DeathDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    DeathStatus = RandomGenerator.StringMaker.Get(),
                    FatherName = RandomGenerator.StringMaker.Get(),
                    FirstName = RandomGenerator.StringMaker.Get(),
                    Gender = RandomGenerator.StringMaker.Get(),
                    IdentificationDescription = RandomGenerator.StringMaker.Get(),
                    IdentificationExpirationDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    IdentificationIssueDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    IdentificationNumber = RandomGenerator.StringMaker.Get(),
                    IdentificationType = RandomGenerator.StringMaker.Get(),
                    IdentifierNumber = RandomGenerator.StringMaker.GetNumeric(5),
                    IdentifierSeri = RandomGenerator.StringMaker.Get(),
                    IdentifierSerial = RandomGenerator.StringMaker.Get(),
                    InquiryDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                    LastName = RandomGenerator.StringMaker.Get(),
                    LatinFatherName = RandomGenerator.StringMaker.Get(),
                    LatinFirstName = RandomGenerator.StringMaker.Get(),
                    LatinLastName = RandomGenerator.StringMaker.Get(),
                    NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                    Nationality = RandomGenerator.StringMaker.Get(),
                    OfficeCode = RandomGenerator.LongMaker.Get(),
                    OfficeName = RandomGenerator.StringMaker.Get(),
                    PersianFatherName = RandomGenerator.StringMaker.Get(),
                    PersianFirstName = RandomGenerator.StringMaker.Get(),
                    PersianLastName = RandomGenerator.StringMaker.Get(),
                    PostalCode = RandomGenerator.LongMaker.Get(),
                    PostalCodeDescription = RandomGenerator.StringMaker.Get(),
                    ShahabCode = RandomGenerator.StringMaker.Get()
                },
                LegalInquireStatus = new List<ResponseLegalInquireStatus>()
                 {
                     new ResponseLegalInquireStatus()
                     {
                          BirthDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                          ForeignCode = RandomGenerator.StringMaker.Get(),
                          InquiryTime = RandomGenerator.LongMaker.Get(),
                          InquiryTimeShamsi = RandomGenerator.StringMaker.GetPerisanDateTime("YYYY-MM-dd HH:mm:ss.fff"),
                          InquiryType = RandomGenerator.StringMaker.Get(),
                          InsertTime = RandomGenerator.LongMaker.Get(),
                          InsertTimeShamsi = RandomGenerator.StringMaker.GetPerisanDateTime("YYYY-MM-dd HH:mm:ss.fff"),
                          LastUpdateTime = RandomGenerator.LongMaker.Get(),
                          LastUpdateTimeShamsi = RandomGenerator.StringMaker.GetPerisanDateTime("YYYY-MM-dd HH:mm:ss.fff"),
                          LegalAuthority = RandomGenerator.StringMaker.Get(),
                          LegalAuthorityResult = RandomGenerator.StringMaker.Get(),
                          LegalImageUrl = RandomGenerator.StringMaker.Get(),
                          LegalVideoUrl = RandomGenerator.StringMaker.Get(),
                          NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                          PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                          SerialNumber = RandomGenerator.StringMaker.Get(),
                          Status = RandomGenerator.StringMaker.Get(),
                          TrackerId = RandomGenerator.StringMaker.Get(),
                          TryCount = RandomGenerator.LongMaker.Get(),
                          User = new ResponseUser()
                              {
                                   EmailVerified = RandomGenerator.BoolMaker.Get(),
                                   FamilyName = RandomGenerator.StringMaker.Get(),
                                   GivenName = RandomGenerator.StringMaker.Get(),
                                   Id = RandomGenerator.LongMaker.Get(),
                                   NationalCodeVerified = RandomGenerator.BoolMaker.Get(),
                                   PhoneNumberVerified = RandomGenerator.BoolMaker.Get(),
                                   Picture = RandomGenerator.StringMaker.Get(),
                                   PreferredUsername = RandomGenerator.StringMaker.Get()
                              }

                     }
                 },
                NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                Picture = RandomGenerator.StringMaker.Get(),
                NationalCodeVerified = RandomGenerator.BoolMaker.Get(),
                PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                PhoneNumberPending = RandomGenerator.StringMaker.GetNumeric(11),
                PhoneNumberVerified = RandomGenerator.BoolMaker.Get(),
                PhysicalVerified = RandomGenerator.BoolMaker.Get(),
                PreferredUserName = RandomGenerator.StringMaker.Get(),
                ReferrerId = RandomGenerator.LongMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
                SejamCode = RandomGenerator.StringMaker.Get(),
                SejamCodeVerified = RandomGenerator.BoolMaker.Get(),
                SignatureImage = RandomGenerator.StringMaker.Get(),
                SocialInfoList = new List<ResponseSocialInfo>()
                {
                     new ResponseSocialInfo()
                     {
                          BpiProfile = new ResponseBpiProfile()
                              {
                                   BirthCertificationNumber = RandomGenerator.StringMaker.Get(),
                                   BirthDate = RandomGenerator.StringMaker.Get(),
                                   BirthPlace = RandomGenerator.StringMaker.Get(),
                                   CustomerMobile = RandomGenerator.StringMaker.GetNumeric(11),
                                   CustomerNumber = RandomGenerator.StringMaker.Get(),
                                   CustomerType = RandomGenerator.StringMaker.Get(),
                                   FatherName = RandomGenerator.StringMaker.Get(),
                                   Gender = RandomGenerator.StringMaker.Get(),
                                   Name = RandomGenerator.StringMaker.Get(),
                                   NationalCode = RandomGenerator.StringMaker.GetNumeric(10)
                              },
                          Main = RandomGenerator.BoolMaker.Get(),
                          PodProfile = new ResponsePodProfile()
                               {
                                     BirthDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                     ClientMetadata = RandomGenerator.StringMaker.Get(),
                                     CreatorId = RandomGenerator.LongMaker.Get(),
                                     Email = RandomGenerator.StringMaker.Get(),
                                     EmailPending = RandomGenerator.StringMaker.Get(),
                                     EmailSystem = RandomGenerator.StringMaker.Get(),
                                     EmailVerified = RandomGenerator.BoolMaker.Get(),
                                     EmailVerifiers = new List<object>(),
                                     FamilyName = RandomGenerator.StringMaker.Get(),
                                     GivenName = RandomGenerator.StringMaker.Get(),
                                     HasPassword = RandomGenerator.BoolMaker.Get(),
                                     Id = RandomGenerator.LongMaker.Get(),
                                     NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                                     NationalCodeVerified = RandomGenerator.BoolMaker.Get(),
                                     PhoneNumber = RandomGenerator.StringMaker.GetNumeric(11),
                                     PhoneNumberPending = RandomGenerator.StringMaker.Get(),
                                     PhoneNumberVerified = RandomGenerator.BoolMaker.Get(),
                                     Picture = RandomGenerator.StringMaker.Get(),
                                     PreferredUsername = RandomGenerator.StringMaker.Get(),
                                     ReferrerId = RandomGenerator.LongMaker.Get(),
                                     Scope = RandomGenerator.StringMaker.Get(),
                                     SignatureImage = RandomGenerator.StringMaker.Get(),
                                     UpdatedAt = RandomGenerator.LongMaker.Get(),
                                     UserMetadata = RandomGenerator.StringMaker.Get(),
                                     ZoneInfo = RandomGenerator.StringMaker.Get(),
                                     LegalInfo = new ResponseLegalInfo()
                                         {
                                                AncestorName = RandomGenerator.StringMaker.Get(),
                                                BirthDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                                BirthPlaceCountry = RandomGenerator.StringMaker.Get(),
                                                BookNo = RandomGenerator.LongMaker.Get(),
                                                BookRow = RandomGenerator.LongMaker.Get(),
                                                CityOfBirth = RandomGenerator.StringMaker.Get(),
                                                DeathDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                                DeathStatus = RandomGenerator.StringMaker.Get(),
                                                FatherName = RandomGenerator.StringMaker.Get(),
                                                FirstName = RandomGenerator.StringMaker.Get(),
                                                Gender = RandomGenerator.StringMaker.Get(),
                                                IdentificationDescription = RandomGenerator.StringMaker.Get(),
                                                IdentificationExpirationDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                                IdentificationIssueDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                                IdentificationNumber = RandomGenerator.StringMaker.Get(),
                                                IdentificationType = RandomGenerator.StringMaker.Get(),
                                                IdentifierNumber = RandomGenerator.StringMaker.GetNumeric(5),
                                                IdentifierSeri = RandomGenerator.StringMaker.Get(),
                                                IdentifierSerial = RandomGenerator.StringMaker.Get(),
                                                InquiryDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                                                LastName = RandomGenerator.StringMaker.Get(),
                                                LatinFatherName = RandomGenerator.StringMaker.Get(),
                                                LatinFirstName = RandomGenerator.StringMaker.Get(),
                                                LatinLastName = RandomGenerator.StringMaker.Get(),
                                                NationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                                                Nationality = RandomGenerator.StringMaker.Get(),
                                                OfficeCode = RandomGenerator.LongMaker.Get(),
                                                OfficeName = RandomGenerator.StringMaker.Get(),
                                                PersianFatherName = RandomGenerator.StringMaker.Get(),
                                                PersianFirstName = RandomGenerator.StringMaker.Get(),
                                                PersianLastName = RandomGenerator.StringMaker.Get(),
                                                PostalCode = RandomGenerator.LongMaker.Get(),
                                                PostalCodeDescription = RandomGenerator.StringMaker.Get(),
                                                ShahabCode = RandomGenerator.StringMaker.Get()
                                         },
                                     ThingInfo = new ResponseThingInfo()
                                         {
                                             Active = RandomGenerator.BoolMaker.Get(),
                                             Id = RandomGenerator.LongMaker.Get(),
                                             Name = RandomGenerator.StringMaker.Get(),
                                             Type = RandomGenerator.StringMaker.Get()
                                         }
                               },
                          Timestamp = RandomGenerator.LongMaker.Get(),
                          Type = RandomGenerator.StringMaker.Get(),
                          Tokens = new ResponseToken()
                              {
                                   AccessToken = RandomGenerator.StringMaker.Get(),
                                   AccessTokenExpiry = RandomGenerator.LongMaker.Get(),
                                   IdToken = RandomGenerator.StringMaker.Get(),
                                   RefreshToken = RandomGenerator.StringMaker.Get()
                              }

                     }
                },
                Sub = RandomGenerator.StringMaker.Get(),
                ThingInfo = new ResponseThingInfo()
                {
                    Active = RandomGenerator.BoolMaker.Get(),
                    Id = RandomGenerator.LongMaker.Get(),
                    Name = RandomGenerator.StringMaker.Get(),
                    Type = RandomGenerator.StringMaker.Get()
                },
                UpdatedAt = RandomGenerator.LongMaker.Get(),
                UserMetadata = RandomGenerator.StringMaker.Get(),
                ZoneInfo = RandomGenerator.StringMaker.Get(),
                EmailVerifiers = new List<object>(),
                ExchangeCodeVerifiers = new List<object>(),
                ForeignCodeVerifiers = new List<object>(),
                NationalCodeVerifiers = new List<object>(),
                PhoneNumberVerifiers = new List<object>(),
                PhysicalVerifiers = new List<object>(),
                Roles = new List<object>(),
                SejamCodeVerifiers = new List<object>()
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Error = "person_not_found",
                ErrorDescription = "Person not found with phone: 088888"
            };
        }
    }
}
