using Mediator.Ex.In.Pod.GetPublicKey.Issuer.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.In.Pod.GetPublicKey.Issuer.Models.GenerateOtpModels
{
    public class GenerateOtpInputRequest
    {
        public string CardNumber { get; set; }
        public string Amount { get; set; }
        public string TerminalTypeCode { get; set; }
        public string Action { get; set; }
        public string CardAcceptorUrl { get; set; }
        public string CardAcceptorEmail { get; set; }
        public string AcceptorTerminalId { get; set; }
        public string OtpRequesterId { get; set; }
        public string PayeeCard { get; set; }
        public string CardAcceptorName { get; set; }
        public GetOtpTypes GetOtpType { get; set; }
    }
}
