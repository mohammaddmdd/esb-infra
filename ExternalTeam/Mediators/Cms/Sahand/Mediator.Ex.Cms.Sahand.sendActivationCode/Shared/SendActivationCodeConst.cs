

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Shared
{
   public class SendActivationCodeConst
    {
        public const string PlainText = "text/plain";
        public const string JsonContentType = "application/json";
        public const string SourceName = "SahandCMS";
        //public const string CmsServiceName = "sendActivationCode";
        public const string CmsServiceName = "sendEMVTokenActivationCode";
        public const string CmsPassword = "CMSHttpPassword";
        public const string CmsUsername = "CMSHttpUsername";
        public const string DecryptedRequest = "DecryptedRequest";
        public const string Require = "REQUIRED_FIELD";
        public const string InvalidLength = "INVALID_LENGTH";
        public const string InvalidFormat = "INVALID_FORMAT";
        public const string InvalidJson = "INVALID_JSON";
        public const string SahandSplitter = "_CBISahand";
        public const string InputRequest = "InputRequest";
        public const string DeviceInfo = "DeviceInfo";
    }
}
