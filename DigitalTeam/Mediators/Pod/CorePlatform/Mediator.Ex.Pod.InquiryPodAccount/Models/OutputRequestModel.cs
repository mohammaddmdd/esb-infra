using Mediator.Ex.Pod.InquiryPodAccount.Helpers;
using Mediator.Ex.Pod.InquiryPodAccount.Shared;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.InquiryPodAccount.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// OutputModels : CardNumber => cardNumber , CellphoneNumber => cellphoneNumber, DepositNumber => depositNumber, NationalCode => nationalCode
        /// OutputModels : Sheba => sheba, UserId => userId, Amount => amount , RequestUUId => requestUUId , BranchCode => branchCode
        /// </summary>
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            var queryString = new Dictionary<string, string>();

            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.CardNumber, ConstVariables.RequestPodPropCardNumber);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.CellphoneNumber, ConstVariables.RequestPodPropCellphoneNumber);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.DepositNumber, ConstVariables.RequestPodPropDepositNumber);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.NationalCode, ConstVariables.RequestPodPropNationalCode);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.Sheba, ConstVariables.RequestPodPropSheba);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.UserId, ConstVariables.RequestPodPropUserId);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.Amount, ConstVariables.RequestPodPropAmount);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.RequestUUId, ConstVariables.RequestPodRequestUUId);
            CommonHelper.CheckNotNullOnAdd(queryString, inputRequest.BranchCode, ConstVariables.RequestPodBranchCode);

            return queryString;
        }
    }
}

