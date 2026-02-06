using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Ex.Pod.EventsFire.Models;
using Mediator.Ex.Pod.EventsFire.Models.InputRequestModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.EventsFire.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };
                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                EventName = "EventFireId",
                EmailInfo = new InputEmailInfo()
                {
                    Bcc = new List<string> { RandomGenerator.StringMaker.Get() },
                    Cc = new List<string> { RandomGenerator.StringMaker.Get() },
                    ConfigId = RandomGenerator.StringMaker.Get(),
                    FileHashes = new List<string> { RandomGenerator.StringMaker.Get() },
                    PlainText = RandomGenerator.StringMaker.Get(),
                    Subject = RandomGenerator.StringMaker.Get()
                },
                PushInfo = new InputPushInfo()
                {
                    AndroidConfig = new InputAndroidConfig()
                    {
                        BlueLightColor = RandomGenerator.StringMaker.Get(),
                        Body = RandomGenerator.StringMaker.Get(),
                        ClickAction = RandomGenerator.StringMaker.Get(),
                        ClickActionType = RandomGenerator.StringMaker.Get(),
                        Color = RandomGenerator.StringMaker.Get(),
                        GreenLightColor = RandomGenerator.StringMaker.Get(),
                        Icon = RandomGenerator.StringMaker.Get(),
                        Image = RandomGenerator.StringMaker.Get(),
                        LightOffDuration = RandomGenerator.StringMaker.Get(),
                        LightOnDuration = RandomGenerator.StringMaker.Get(),
                        RedLightColor = RandomGenerator.StringMaker.Get(),
                        Sound = RandomGenerator.StringMaker.Get(),
                        Title = RandomGenerator.StringMaker.Get()
                    },
                    Platforms = new List<string> { RandomGenerator.StringMaker.Get() },
                    Data = new Dictionary<string, string>() { { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() } },
                    AppId = RandomGenerator.StringMaker.Get(),
                    Image = RandomGenerator.StringMaker.Get(),
                    Title = RandomGenerator.StringMaker.Get()
                },
                RecipientInfos = new List<InputRecipientInfos>
                {
                    new InputRecipientInfos
                    {
                        PrimaryId = RandomGenerator.StringMaker.Get(),
                        PrimaryIdType = RandomGenerator.StringMaker.Get(),
                        Variables = new Dictionary<string, string> { { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() } },
                        EmailInfo= new InputEmailInfo ()
                        {
                            Bcc = new List<string> { RandomGenerator.StringMaker.Get() },
                            Cc = new List<string> { RandomGenerator.StringMaker.Get() },
                            ConfigId = RandomGenerator.StringMaker.Get(),
                            FileHashes = new List<string> { RandomGenerator.StringMaker.Get() },
                            PlainText = RandomGenerator.StringMaker.Get(),
                            Subject = RandomGenerator.StringMaker.Get()
                        },
                        PushInfo= new InputRecepientPushInfo ()
                        {
                            AndroidConfig = new InputAndroidConfig()
                            {
                                BlueLightColor = RandomGenerator.StringMaker.Get(),
                                Body = RandomGenerator.StringMaker.Get(),
                                ClickAction = RandomGenerator.StringMaker.Get(),
                                ClickActionType = RandomGenerator.StringMaker.Get(),
                                Color = RandomGenerator.StringMaker.Get(),
                                GreenLightColor = RandomGenerator.StringMaker.Get(),
                                Icon = RandomGenerator.StringMaker.Get(),
                                Image = RandomGenerator.StringMaker.Get(),
                                LightOffDuration = RandomGenerator.StringMaker.Get(),
                                LightOnDuration = RandomGenerator.StringMaker.Get(),
                                RedLightColor = RandomGenerator.StringMaker.Get(),
                                Sound = RandomGenerator.StringMaker.Get(),
                                Title = RandomGenerator.StringMaker.Get()
                            },
                            Platforms = new List<string> { RandomGenerator.StringMaker.Get() },
                            Data = new Dictionary<string, string>() { { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() } },
                            AppId = RandomGenerator.StringMaker.Get(),
                            Image = RandomGenerator.StringMaker.Get(),
                            Title = RandomGenerator.StringMaker.Get()
                        },
                        FinalMobileNumber=RandomGenerator.StringMaker.Get(),
                        SecondaryId=RandomGenerator.StringMaker.Get(),
                        SecondaryIdType=RandomGenerator.StringMaker.Get()
                    }
                },
                Variables = new Dictionary<string, string> { { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() } }
            };
        }
    }
}
