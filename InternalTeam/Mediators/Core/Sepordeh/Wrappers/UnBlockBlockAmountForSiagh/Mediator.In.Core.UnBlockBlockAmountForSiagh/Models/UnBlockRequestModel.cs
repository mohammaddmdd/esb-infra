using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnBlockBlockAmountForSiagh.Start.Models
{
    internal class UnBlockRequestModel
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }

        public string LetterReceiptDate { get; set; }
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public string LetterNumber { get; set; }
        public string LetterDate { get; set; }
        public string DeadlineDate { get; set; }
        public string LetterCause { get; set; }
        public string ContextImage { get; set; }
        public string SwiftCode { get; set; }
        public string RelatedLetterNumber { get; set; }
        public decimal? CanceledBlockAmounts { get; set; }
        public bool Haspassword { get; set; }
        public string Password { get; set; }
        public string TransactionId { get; set; }
        public Port UnblockPort { get; set; } = 0;
        public int? PersonType { get; set; }
        public int? Organization { get; set; }
        public string PersonCode { get; set; }
        public string BlockLetterNumber { get; set; }
        /// <summary>
        /// کد پیگیری سیاق
        /// </summary>
        public long? TrackingCode { get; set; }
        public bool? BlockOrUnblockWithService { get; set; }

        internal static UnBlockRequestModel Create(InputRequestModel request)
        {
            return new UnBlockRequestModel()
            {

                DepositNumber = "",
                Iban = request.Iban,
                LetterReceiptDate = request.LetterReceiptDateUnBlock,
                LetterTitle = request.LetterTitleUnBlock,
                LetterContext = request.LetterContextUnBlock,
                LetterNumber = request.LetterNumberUnBlock.ToSafeString(),
                LetterDate = request.LetterDateUnBlock,
                DeadlineDate = request.DeadlineDateUnBlock,
                LetterCause = request.LetterCauseUnBlock,
                ContextImage = request.ContextImageUnBlock,
                RelatedLetterNumber =  request.RelatedLetterNumber,
                SwiftCode = request.SwiftCode,
                CanceledBlockAmounts = request.CanceledBlockAmounts,
                Haspassword = request.Haspassword,
                Password = request.Password,
                TransactionId = request.TransactionId,
                Organization = request.Organization,
                BlockOrUnblockWithService = request.BlockOrUnblockWithService

            };
        }
    }
}
