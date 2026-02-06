using System.Linq;
using Mediator.Ex.Pod.EventsFire.Models;
using Mediator.Ex.Pod.EventsFire.Models.OutputRequestModels;

namespace Test.Unit.Mediators.Pod.EventsFire.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public static OutputRequest CreateSuccess(InputRequest request, string fireId)
        {          
            return new OutputRequest
            {
                FireId = fireId,
                EmailInfo = new OutputEmailInfo()
                {
                    Bcc = request.EmailInfo.Bcc,
                    Cc = request.EmailInfo.Cc,
                    ConfigId = request.EmailInfo.ConfigId,
                    FileHashes = request.EmailInfo.FileHashes,
                    PlainText = request.EmailInfo.PlainText,
                    Subject = request.EmailInfo.Subject,
                },
                PushInfo = new OutputPushInfo()
                {
                    AndroidConfig = new OutputAndroidConfig()
                    {
                        BlueLightColor = request.PushInfo.AndroidConfig.BlueLightColor,
                        Body = request.PushInfo.AndroidConfig.Body,
                        ClickAction = request.PushInfo.AndroidConfig.ClickAction,
                        ClickActionType = request.PushInfo.AndroidConfig.ClickActionType,
                        Color = request.PushInfo.AndroidConfig.Color,
                        GreenLightColor = request.PushInfo.AndroidConfig.GreenLightColor,
                        Icon = request.PushInfo.AndroidConfig.Icon,
                        Image = request.PushInfo.AndroidConfig.Image,
                        LightOffDuration = request.PushInfo.AndroidConfig.LightOffDuration,
                        LightOnDuration = request.PushInfo.AndroidConfig.LightOnDuration,
                        RedLightColor = request.PushInfo.AndroidConfig.RedLightColor,
                        Sound = request.PushInfo.AndroidConfig.Sound,
                        Title = request.PushInfo.AndroidConfig.Title,
                    },
                    Platforms = request.PushInfo.Platforms.ToList(),
                    Data = request.PushInfo.Data,
                    AppId = request.PushInfo.AppId,
                    Image = request.PushInfo.Image,
                    Title = request.PushInfo.Title
                },
                RecipientInfos = new System.Collections.Generic.List<OutputRecipientInfos>()
                {
                    new OutputRecipientInfos()
                    {
                        PrimaryId=request.RecipientInfos.FirstOrDefault().PrimaryId,
                        PrimaryIdType = request.RecipientInfos.FirstOrDefault().PrimaryIdType,
                        Variables = request.RecipientInfos.FirstOrDefault().Variables,
                        EmailInfo= new OutputEmailInfo()
                        {
                            Bcc=request.RecipientInfos.FirstOrDefault().EmailInfo.Bcc,
                            Cc = request.RecipientInfos.FirstOrDefault().EmailInfo.Cc,
                            ConfigId =request.RecipientInfos.FirstOrDefault().EmailInfo.ConfigId,
                            FileHashes = request.RecipientInfos.FirstOrDefault().EmailInfo.FileHashes,
                            PlainText =request.RecipientInfos.FirstOrDefault().EmailInfo.PlainText,
                            Subject = request.RecipientInfos.FirstOrDefault().EmailInfo.Subject,
                        },
                        PushInfo=new OutputPushInfo ()
                        {
                            AndroidConfig = new OutputAndroidConfig ()
                            {
                                BlueLightColor=request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.BlueLightColor,
                                Body = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Body,
                                ClickAction = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.ClickAction,
                                ClickActionType = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.ClickActionType,
                                Color = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Color,
                                GreenLightColor = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.GreenLightColor,
                                Icon = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Icon,
                                Image = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Image,
                                LightOffDuration = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.LightOffDuration,
                                LightOnDuration = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.LightOnDuration,
                                RedLightColor = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.RedLightColor,
                                Sound = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Sound,
                                Title = request.RecipientInfos.FirstOrDefault().PushInfo.AndroidConfig.Title,
                            },
                            Platforms = request.RecipientInfos.FirstOrDefault().PushInfo.Platforms.ToList(),
                            Data = request.RecipientInfos.FirstOrDefault().PushInfo.Data,
                            AppId = request.RecipientInfos.FirstOrDefault().PushInfo.AppId,
                            Image = request.RecipientInfos.FirstOrDefault().PushInfo.Image,
                            Title = request.RecipientInfos.FirstOrDefault().PushInfo.Title                           
                        },
                        FinalMobileNumber=request.RecipientInfos.FirstOrDefault().FinalMobileNumber,
                        SecondaryId=request.RecipientInfos.FirstOrDefault().SecondaryId,
                        SecondaryIdType=request.RecipientInfos.FirstOrDefault().SecondaryIdType
                    }
                },
                Variables = request.Variables
            };
        }
    }
}
