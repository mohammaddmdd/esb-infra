using System;
using Fanap.IPG.Common.IPGApplication;

namespace Fanap.IPG.Common.Models.CoreChannel
{
    public class ChannelActionResult
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public object ResultData { get; set; }
        public bool IsSuccess { get; set; }

        public ChannelActionResult()
        {
            Message = string.Empty;
        }

        public IIPGMessage IpgMessage{
            set
            {
               RsCode = value.RsCode;
               Message = value.Message;
            }
        }

        public void SetMessage(string providerRsCode, ServiceProviders thirdParty)
        {
            try
            {
                var mappedMessage = Messages.GetThirdPartyMappedMessage(thirdParty.ToString(), providerRsCode);
                RsCode = mappedMessage.RsCode;
                Message = mappedMessage.Message;
            }
            catch (Exception ex)
            {
            }
        }
    }
}