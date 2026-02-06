using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.HandShake.Models;

namespace Test.Unit.Mediators.Pod.Ipg.HandShake.Builders.ResponseModelBuilder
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
        public static TheoryData<InputTest, string> SuccessModelDgt
        {
            get
            {
                var theoryData = new TheoryData<InputTest, string>
                {
                    { InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson()), "0" },
                    { InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson()), "100001" }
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

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullClientModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullClientAllowedGrantTypes().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullClientAllowedRedirectUris().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullClientAllowedScopes().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullDevice().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullDeviceLocation().ToJson()),

                };

                return theoryData;
            }
        }

        public static Response BuildSuccessModel()
        {
            return new Response()
            {
                Algorithm = RandomGenerator.StringMaker.Get(10),
                Client = new Client
                {
                    Active = true,
                    AllowedGrantTypes = new List<string> {
                        RandomGenerator.StringMaker.Get(5),
                        RandomGenerator.StringMaker.Get(5),
                        RandomGenerator.StringMaker.Get(5)
                    },
                    AllowedRedirectUris = new List<string> {
                        RandomGenerator.StringMaker.Get(5)
                    },
                    AllowedScopes = new List<string> {
                        RandomGenerator.StringMaker.Get(5),
                        RandomGenerator.StringMaker.Get(5),
                        RandomGenerator.StringMaker.Get(5),
                        RandomGenerator.StringMaker.Get(5),
                    },
                    CaptchaEnabled = false,
                    ClientId = RandomGenerator.StringMaker.Get(20),
                    Id = RandomGenerator.LongMaker.Get(),
                    LoginUrl = RandomGenerator.StringMaker.Get(200),
                    Name = RandomGenerator.StringMaker.Get(10),
                    PkceEnabled = false,
                    Roles = new List<string> {
                        RandomGenerator.StringMaker.Get(10),
                        RandomGenerator.StringMaker.Get(10),
                        RandomGenerator.StringMaker.Get(10)
                    },
                    SignupEnabled = true,
                    SupportNumber = RandomGenerator.StringMaker.Get(10),
                    TwoFaEnabled = false,
                    Url = RandomGenerator.StringMaker.Get(10),
                    UserId = RandomGenerator.LongMaker.Get()
                },
                Device = new Device
                {
                    AppVersion = RandomGenerator.StringMaker.GetNumeric(1),
                    Current = false,
                    Id = RandomGenerator.LongMaker.Get(),
                    Ip = RandomGenerator.StringMaker.Get(15),
                    Language = RandomGenerator.StringMaker.Get(2),
                    LastAccessTime = RandomGenerator.LongMaker.Get(),
                    Location = new Location
                    {
                        Lat = RandomGenerator.LongMaker.Get(),
                        Lon = RandomGenerator.LongMaker.Get(),
                        CountryCode = RandomGenerator.StringMaker.Get(2),
                        Name = RandomGenerator.StringMaker.Get(2)
                    },
                    Name = RandomGenerator.StringMaker.Get(10),
                    Os = RandomGenerator.StringMaker.Get(10),
                    OsVersion = RandomGenerator.StringMaker.Get(10),
                    Uid = RandomGenerator.StringMaker.Get(10)
                },
                ExpiresIn = RandomGenerator.LongMaker.Get(),
                KeyFormat = RandomGenerator.StringMaker.Get(3),
                KeyId = RandomGenerator.StringMaker.Get(30),
                PublicKey = RandomGenerator.StringMaker.Get(300)
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Error = "invalid_device",
                ErrorDescription = "Device uid is required"
            };
        }

        public static Response BuildBaseNullModel()
        {
            return new Response()
            {
                Algorithm = null,
                Client = new Client
                {
                    Active = null,
                    AllowedGrantTypes = new List<string> { },
                    AllowedRedirectUris = new List<string> { },
                    AllowedScopes = new List<string> { },
                    CaptchaEnabled = null,
                    ClientId = null,
                    Id = null,
                    LoginUrl = null,
                    Name = null,
                    PkceEnabled = null,
                    Roles = new List<string> { },
                    SignupEnabled = true,
                    SupportNumber = null,
                    TwoFaEnabled = false,
                    Url = null,
                    UserId = null
                },
                Device = new Device
                {
                    AppVersion = null,
                    Current = null,
                    Id = null,
                    Ip = null,
                    Language = null,
                    LastAccessTime = null,
                    Location = new Location
                    {
                        Lat = null,
                        Lon = null,
                        CountryCode = null,
                        Name = null
                    },
                    Name = null,
                    Os = null,
                    OsVersion = null,
                    Uid = null
                },
                ExpiresIn = null,
                KeyFormat = null,
                KeyId = RandomGenerator.StringMaker.Get(10),
                PublicKey = null
            };
        }

        public static Response BuildNullClientModel()
        {
            var model = BuildBaseNullModel();
            model.Client = null;
            return model;
        }

        public static Response BuildNullClientAllowedGrantTypes()
        {
            var model = BuildBaseNullModel();
            model.Client.AllowedGrantTypes = null;
            return model;
        }

        public static Response BuildNullClientAllowedRedirectUris()
        {
            var model = BuildBaseNullModel();
            model.Client.AllowedRedirectUris = null;
            return model;
        }

        public static Response BuildNullClientAllowedScopes()
        {
            var model = BuildBaseNullModel();
            model.Client.AllowedScopes = null;
            return model;
        }

        public static Response BuildNullDevice()
        {
            var model = BuildBaseNullModel();
            model.Device = null;
            return model;
        }

        public static Response BuildNullDeviceLocation()
        {
            var model = BuildBaseNullModel();
            model.Device.Location = null;
            return model;
        }

    }
}
