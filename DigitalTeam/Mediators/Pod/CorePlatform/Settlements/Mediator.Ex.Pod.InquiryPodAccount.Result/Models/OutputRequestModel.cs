namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models
{
    public class OutputRequest
    {
        public string UserId { get; set; }

        public string SourceDepositNumber { get; set; }

        public string SourceIban { get; set; }

        public string SourceCardNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string GuildCode { get; set; }

        public string Wallet { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public string ToolCode { get; set; }

        public string DestinationToolId { get; set; }

        public string Description { get; set; }

        public bool? SendSms { get; set; }

        public string TransactionId { get; set; }

        public string PaymentId { get; set; }

        public bool? VerificationNeeded { get; set; }

        public bool? AutoVerify { get; set; }

        public string UniqueId { get; set; }

        public string ReturnDepositNumber { get; set; }


        /// <summary>
        /// توکن داتینی
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// شماره کد شعبه بانک
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// لیست بابت بانک
        /// </summary>
        public string DetailType { get; set; }

        /// <summary>
        /// شرح مبدا
        /// </summary>
        public string SourceDescription { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ExtraInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userId)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                UserId = userId,
                Amount = inputRequest.Amount,
                AutoVerify = inputRequest.AutoVerify,
                Currency = inputRequest.Currency,
                Description = inputRequest.Description,
                DestinationToolId = inputRequest.DestinationToolId,
                FirstName = inputRequest.FirstName,
                GuildCode = inputRequest.GuildCode,
                LastName = inputRequest.LastName,
                PaymentId = inputRequest.PaymentId,
                SendSms = inputRequest.SendSms,
                ToolCode = inputRequest.ToolCode,
                TransactionId = inputRequest.TransactionId,
                VerificationNeeded = inputRequest.VerificationNeeded,
                Wallet = inputRequest.Wallet,
                SourceCardNumber = inputRequest.SourceCardNumber,
                SourceDepositNumber = inputRequest.SourceDepositNumber,
                SourceIban = inputRequest.SourceIban,
                UniqueId = inputRequest.UniqueId,
                ReturnDepositNumber = inputRequest.ReturnDepositNumber,
                Token = inputRequest.Token,
                BranchCode = inputRequest.BranchCode,
                DetailType = inputRequest.DetailType,
                SourceDescription = inputRequest.SourceDescription,
                ExtraInfo = inputRequest.ExtraInfo
            };
        }
    }
}