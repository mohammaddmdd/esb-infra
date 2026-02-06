using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.HeaderBuilder
{
    public class HeaderBuilder
    {
        public static Dictionary<string, string> Create(DispatcherMessage dispatcherMessage)
        {
            Dictionary<string, string> result = new Dictionary<string, string>
            {
                { Const.TrackIdKey, CreateTrackId(dispatcherMessage) },
                { Const.ServiceIdKey, dispatcherMessage.ApiOptions[Const.ServiceIdKey] },
                { Const.HeaderUserNameKey, dispatcherMessage.ApiOptions[Const.UsernameKey] },
                { Const.HeaderPasswordKey, dispatcherMessage.ApiOptions[Const.PasswordKey] },
            };

            return result;
        }
        private static string CreateTrackId(DispatcherMessage dispatcherMessage)
        {
            var partOfUsername = dispatcherMessage.ApiOptions[Const.UsernameKey].Substring(0, 4);
            string trakCode = $"{DateTime.Now.ToString("yyyyMMdd")}{partOfUsername}{GenerateRandomString()}";
            return trakCode;
        }
      
        private static string GenerateRandomString()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[12];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            var finalString = new string(stringChars);
            return finalString;
        }
    }
}
