using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{



    public class FidaToken
    {

        public string access_token { get; set; }
        public string token_type { get; set; }
        public long expires_in { get; set; }
        //public string @.expires_in { get; set; }
        //public string @.expires { get; set; }
        //public FidaToken()
        //{
        //    this.ExpiresIn = 0;
        //}
        //public FidaToken(string accessToken, string tokenType, int expIn, string issued, string exp)
        //{
        //    this.AccessToken = accessToken;
        //    this.TokenType = tokenType;
        //    this.ExpiresIn = expIn;
        //    this.Issued = issued;
        //    this.Expires = exp;
        //}
    }

    public class BillChargeToken
    {
        public string JWTToken { get; set; }
        public long ExpiresIn { get; set; }
    }
    public class SwitchToken
    {
        public string AccessToken { get; set; }
        public string XSRFTOKEN { get; set; }
    }

    public class ResultMessageModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        //public DateTime TransDate { get; set; }
        public ResultData ResultData { get; set; }

    }

    public class ResultData
    {
        public List<ThirdPartyMsgMappingModel> Mappings { get; set; }
        public List<Message> Messages { get; set; }
    }

    public class ThirdPartyMsgMappingModel:Message
    {
        public string SourceName { get; set; }
        public string SourceRsCode { get; set; }
     

        public static ThirdPartyMsgMappingModel Set(ThirdPartyMsgMapping model)
        {
            if (model == null)
                return null;
            return new ThirdPartyMsgMappingModel()
            {
                SourceName = model.SourceName,
                SourceRsCode = model.SourceRsCode,
                RsCode = model.ResultMessage?.RsCode ?? 0,
                FaMessage = model.ResultMessage?.FaMessage,
                EnMessage = model.ResultMessage?.EnMessage,
                Title = model.ResultMessage?.Title
            };
        }

    }

    public class Message
    {
        public int RsCode { get; set; }
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
        public string Title { get; set; }

        public Message()
        {
            RsCode = 0;
            FaMessage = "به علت بروز مشکل عملیات شما انجام نشد";
            EnMessage = "Your operation failed due to the a problem";
            Title = "UnknownError";
        }

        public static Message Set(ThirdPartyMsgMappingModel model)
        {
            if (model == null)
                return null;
            return new Message
            {
                RsCode = model.RsCode,
                FaMessage = model.FaMessage,
                EnMessage = model.EnMessage,
                Title = model.Title
            };
        }
        public static Message Set(ResultMessage model)
        {
            if (model == null)
                return null;
            return new Message
            {
                RsCode = model.RsCode,
                FaMessage = model.FaMessage,
                EnMessage = model.EnMessage,
                Title = model.Title
            };
        }
    }
}

