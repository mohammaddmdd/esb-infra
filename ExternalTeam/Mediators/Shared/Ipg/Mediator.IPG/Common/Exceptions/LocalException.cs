using Fanap.IPG.Common.IPGApplication;
using System;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Fanap.IPG.Common.Exceptions
{
    public sealed class LocalException : Exception
    {
        public string ResultMessage { get; set; }
        public MessageResult ResultCode { get; set; } = MessageResult.Unknown;
        public int MerchId { get; set; }
        public int TermId { get; set; }
        public IIPGMessage IPGMessage { get; set; } = Messages.UnknownError;

        public LocalException(string message, string resultMessage, IIPGMessage ipgMessage, params string[] data)
            : base(message)
        {
            IPGMessage = ipgMessage;
            ResultMessage = resultMessage;

            if (ipgMessage.RsCode < 1000)
                ResultCode = (MessageResult)ipgMessage.RsCode;

            Data["IPGMessage"] = ipgMessage.ToJson();

            if (data.Length % 2 != 0) return;

            for (var i = 0; i < data.Length; i += 2)
                Data.Add(data[i], data[i + 1] ?? "");
        }
        public LocalException(string message, IIPGMessage ipgMessage, params string[] data)
            : base(message)
        {
            IPGMessage = ipgMessage;
            ResultMessage = ipgMessage.Message;

            if (ipgMessage.RsCode < 1000)
                ResultCode = (MessageResult)ipgMessage.RsCode;

            Data["IPGMessage"] = ipgMessage.ToJson();

            if (data.Length % 2 != 0) return;

            for (var i = 0; i < data.Length; i += 2)
                Data.Add(data[i], data[i + 1] ?? "");
        }
        public LocalException(string message, IIPGMessage ipgMessage, MessageResult resultCode, int termId, int merchId, params object[] data)
            : base(message)
        {
            TermId = termId;
            MerchId = merchId;
            IPGMessage = ipgMessage;
            ResultMessage = ipgMessage.Message;
            ResultCode = resultCode;

            Data["IPGMessage"] = IPGMessage.ToJson();

            if (data.Length % 2 != 0) return;

            for (var i = 0; i < data.Length; i += 2)
                Data.Add(data[i], data[i + 1] ?? "");

        }
        public LocalException(string message, IIPGMessage ipgMessage, MessageResult resultCode, params object[] data) 
            :this(message,ipgMessage,resultCode,0,0,data) { }



        /// <summary>
        /// از این کانستراکتور استفاده نشود
        /// </summary>
        public LocalException(string message, string resultMessage, params object[] data)
            : base(message)
        {
            ResultMessage = resultMessage;

            //IPGMessage = Messages.GetIPGMessageByText(resultMessage);
            if (data.Length % 2 != 0) return;

            for (var i = 0; i < data.Length; i += 2)
                Data.Add(data[i], data[i + 1] ?? "");
        }

        /// <summary>
        /// از این کانستراکتور استفاده نشود
        /// </summary>
        public LocalException(string message, string resultMessage, MessageResult resultCode, params object[] data)
            : base(message)
        {
            IPGMessage = Messages.GetIPGMessageByRsCode((int) resultCode);
            ResultMessage = resultMessage;
            ResultCode = resultCode;
            Data["ResultCode"] = resultCode;
            Data["IPGMessage"] = IPGMessage.ToJson();

            if (data.Length % 2 != 0) return;

            for (var i = 0; i < data.Length; i += 2)
                if (Data.Contains(data[i]))// check if does not exist
                    Data[data[i]] = data[i + 1] ?? "";
                else
                    Data.Add(data[i], data[i + 1] ?? "");
        }



        ////BsChannel exceptions
        //public ChannelResultCodes ErrorCode { get; set; }
        //public ActionType Action { get; set; }

        //public LocalException(string message, ChannelResultCodes errorCode, string resultMessage, params object[] data)
        //    : base(message)
        //{
        //    ResultMessage = resultMessage;
        //    ErrorCode = errorCode;

        //    if (data.Length % 2 == 0)
        //        for (int i = 0; i < data.Length; i += 2)
        //            Data.Add(data[i], data[i + 1] ?? string.Empty);
        //}


        //public LocalException(string message, ChannelResultCodes errorCode, ActionType action, string resultMessage, params object[] data)
        //    : base(message)
        //{
        //    ResultMessage = resultMessage;
        //    ErrorCode = errorCode;
        //    Action = action;

        //    if (data.Length % 2 == 0)
        //        for (int i = 0; i < data.Length; i += 2)
        //            Data.Add(data[i], data[i + 1] ?? string.Empty);
        //}
    }
}
