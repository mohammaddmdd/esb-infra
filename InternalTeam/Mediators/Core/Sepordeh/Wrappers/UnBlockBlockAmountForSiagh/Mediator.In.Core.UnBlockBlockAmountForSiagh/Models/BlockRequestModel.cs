using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnBlockBlockAmountForSiagh.Start.Models
{
    internal class BlockRequestModel
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string LetterReceiptDate { get; set; }
        [Description("عنوان نامه")]
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public string LetterNumber { get; set; }
        public string LetterDate { get; set; }
        public string DeadlineDate { get; set; }
        public string LetterCause { get; set; }
        public string ContextImage { get; set; }
        public string SwiftCode { get; set; }
        public decimal BlockAmounts { get; set; }
        public bool Haspassword { get; set; }
        public string Password { get; set; }
        public string TransactionId { get; set; }
        public Port BlockPort { get; set; } = 0;
        public int? Organization { get; set; }
        public int? PersonType { get; set; }
        public string PersonCode { get; set; }
        /// <summary>
        /// کد پیگیری سیاق
        /// </summary>
        public long? TrackingCode { get; set; }
        public bool? BlockOrUnblockWithService { get; set; }

        internal static BlockRequestModel Create(InputRequestModel request)
        {
            return new BlockRequestModel() { 

                DepositNumber = "",
                Iban = request.Iban,
                LetterReceiptDate = request.LetterReceiptDate,
                LetterTitle = request.LetterTitle,
                LetterContext = request.LetterContext,
                LetterNumber = request.LetterNumber.ToSafeString(),    
                LetterDate = request.LetterDate,
                DeadlineDate = request.DeadlineDate,
                LetterCause = request.LetterCause,
                ContextImage = request.ContextImage,
                SwiftCode   = request.SwiftCode,
                BlockAmounts = request.BlockAmounts,
                Haspassword = request.Haspassword,
                Password = request.Password,
                TransactionId = request.TransactionId,
                Organization = request.Organization,
                BlockOrUnblockWithService = request.BlockOrUnblockWithService
            
            };
        }

    }
    internal enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}
