using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.InquiryPodAccount.Shared
{
    public static class ConstVariables
    {
        public const string KeyTokenIssuer = "_token_issuer_";
        public const string KeyToken = "_token_";
        public const string ValueTokenIssuer = "PodTokenIssuer";// in case of changes in Doc "PodIpgTokenIssuer";
        public const string ValueToken = "PodToken";//in case of changes in Doc  "PodIpgToken";
        public const string ContentTypeTextPlain = "text/plain";
        /// <summary>
        /// key of querystring to pod values
        /// </summary>
        public const string RequestPodPropSheba = "sheba";
        public const string RequestPodPropDepositNumber = "depositNumber";
        public const string RequestPodPropCardNumber = "cardNumber";
        public const string RequestPodPropUserId = "userId";
        public const string RequestPodPropCellphoneNumber = "cellphoneNumber";
        public const string RequestPodPropNationalCode = "nationalCode";
        public const string RequestPodPropAmount = "amount";
        public const string RequestPodRequestUUId = "requestUUId";
        public const string RequestPodBranchCode = "branchCode";
        /// <summary>
        /// name of properties of esb in validation
        /// </summary>
        public const string RequestEsbPropSheba = "Sheba";
        public const string RequestEsbPropDepositNumber = "DepositNumber";
        public const string RequestEsbPropCardNumber = "CardNumber";
        public const string RequestEsbPropUserId = "UserId";
        public const string RequestEsbPropCellphoneNumber = "CellphoneNumber";
        public const string RequestEsbPropNationalCode = "NationalCode";
        public const string PodMessageSource = "PodIpg";//in case of changes in Doc  Pod

        public const string KeyNameGetExtra = "REQUEST-MEDIATOR.EX.POD.INQUIRYPODACCOUNT";
        public const string KeyNameSetExtra = "RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT";
    }
}

