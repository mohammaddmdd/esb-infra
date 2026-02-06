using Mediator.Ex.Pod.InquiryPodAccount.Helpers;
using Mediator.Ex.Pod.InquiryPodAccount.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Pod.InquiryPodAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره شبای پادی
        /// </summary>
        public string Sheba { get; set; }
        /// <summary>
        /// شماره حساب پادی
        /// </summary>
        public string DepositNumber { get; set; }
        /// <summary>
        /// شماره کارت پادی
        /// </summary>
        public string CardNumber { get; set; }
        /// <summary>
        /// شناسه کاربر در پاد
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// شماره موبایل تایید شده کاربر در پاد
        /// </summary>
        public string CellphoneNumber { get; set; }
        /// <summary>
        /// لی تایید شده کاربر در پاد
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// شناسه منحصر به فرد سرویس
        /// </summary>
        public string RequestUUId { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// توکن
        /// </summary>
        public string Token { get; set; }


        internal bool HasOnlyOneValidProp()
        {
            int errorCountOnParam = 0;

            CommonHelper.CheckPropHasValue(CardNumber, ref errorCountOnParam);
            CommonHelper.CheckPropHasValue(CellphoneNumber, ref errorCountOnParam);
            CommonHelper.CheckPropHasValue(DepositNumber, ref errorCountOnParam);
            CommonHelper.CheckPropHasValue(NationalCode, ref errorCountOnParam);
            CommonHelper.CheckPropHasValue(Sheba, ref errorCountOnParam);
            CommonHelper.CheckPropHasValue(UserId, ref errorCountOnParam);

            return !(errorCountOnParam > 1);
        }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(Sheba) && string.IsNullOrWhiteSpace(DepositNumber) && string.IsNullOrWhiteSpace(CardNumber) && string.IsNullOrWhiteSpace(UserId) && string.IsNullOrWhiteSpace(NationalCode) && string.IsNullOrWhiteSpace(CellphoneNumber))
            {
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropCardNumber, ParamPath = ConstVariables.RequestEsbPropCardNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropCellphoneNumber, ParamPath = ConstVariables.RequestEsbPropCellphoneNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropDepositNumber, ParamPath = ConstVariables.RequestEsbPropDepositNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropNationalCode, ParamPath = ConstVariables.RequestEsbPropNationalCode, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropSheba, ParamPath = ConstVariables.RequestEsbPropSheba, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 1038, ParamName = ConstVariables.RequestEsbPropUserId, ParamPath = ConstVariables.RequestEsbPropUserId, Values = null });
            }

            if (errorList.Any())
                throw new MediatorException("AllInputRequestPropertiesAreNullOrEmpty", 3553, errorList);
        }
    }
}
