using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.EventsFire.Shared
{
    internal class Settings
    {

        #region ApiOptions

        public const string UseQueueRequest = "Ex-EventsFire-UseQueueRequest";
        public const string PodToken = "PodToken";
        public const string PeerName = "Ex-EventsFire-PeerName";
        public const string QueueTTL = "Ex-EventsFire-QueueTTL";
        public const string MethodUrl = "Ex-EventsFire-MethodUrl";
        public const string QueueAddress = "Ex-EventsFire-QueueAddress";



        public const string QueueNameIn = "Ex-EventsFire-QueueNameIn";
        public const string QueueNameOut = "Ex-EventsFire-QueueNameOut";
        public const string QueueUserName = "Ex-EventsFire-QueueUserName";
        public const string QueuePassword = "Ex-EventsFire-QueuePassword";

        #endregion





        #region StaticValues

        public const string DuplicateCodes = "PodSameErrorCodesWithDifferentMessage";





        #endregion
    }
}
