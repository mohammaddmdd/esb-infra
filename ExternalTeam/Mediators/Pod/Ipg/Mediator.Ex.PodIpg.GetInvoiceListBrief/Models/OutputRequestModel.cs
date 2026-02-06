using Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "size", inputRequest.Size.ToString() }
            };
            CommonHelper.CheckNotNull(queryString, inputRequest.Id, "id");
            CommonHelper.CheckNotNull(queryString, inputRequest.BillNumber, "billNumber");
            CommonHelper.CheckNotNull(queryString, inputRequest.UniqueNumber, "uniqueNumber");
            CommonHelper.CheckNotNull(queryString, inputRequest.TrackerId, "trackerId");
            CommonHelper.CheckNotNull(queryString, inputRequest.FirstId, "firstId");
            CommonHelper.CheckNotNull(queryString, inputRequest.LastId, "lastId");
            CommonHelper.CheckNotNull(queryString, inputRequest.PayableAmountFrom, "payableAmountFrom");
            CommonHelper.CheckNotNull(queryString, inputRequest.PayableAmountTo, "payableAmountTo");
            CommonHelper.CheckNotNull(queryString, inputRequest.BillSettled, "billSettled");
            CommonHelper.CheckNotNull(queryString, inputRequest.Offset, "offset");
            CommonHelper.CheckNotNull(queryString, inputRequest.FromDate, "fromDate");
            CommonHelper.CheckNotNull(queryString, inputRequest.ToDate, "toDate");
            CommonHelper.CheckNotNull(queryString, inputRequest.BusinessId, "businessId");
            CommonHelper.CheckNotNull(queryString, inputRequest.ReferenceNumber, "referenceNumber");
            CommonHelper.CheckNotNull(queryString, inputRequest.TerminalNumber, "terminalNumber");
            CommonHelper.CheckNotNull(queryString, inputRequest.UserId, "userId");
            CommonHelper.CheckNotNull(queryString, inputRequest.NationalCode, "nationalCode");
            CommonHelper.CheckNotNull(queryString, inputRequest.Email, "email");
            CommonHelper.CheckNotNull(queryString, inputRequest.DebitCardNumber, "debitCardNumber");
            CommonHelper.CheckNotNull(queryString, inputRequest.Query, "query");
            CommonHelper.CheckNotNull(queryString, inputRequest.PaymentGateway, "paymentGateway");
            CommonHelper.CheckNotNull(queryString, inputRequest.Withdrawable, "withdrawable");
            CommonHelper.CheckNotNull(queryString, inputRequest.Rrn, "rrn");
            CommonHelper.CheckNotNull(queryString, inputRequest.IsCanceled, "isCanceled");
            CommonHelper.CheckNotNull(queryString, inputRequest.IsPayed, "isPayed");
            CommonHelper.CheckNotNull(queryString, inputRequest.IsClosed, "isClosed");
            CommonHelper.CheckNotNull(queryString, inputRequest.IsWaiting, "isWaiting");
            CommonHelper.CheckNotNull(queryString, inputRequest.GuildCode, "guildCode");
            CommonHelper.CheckNotNull(queryString, inputRequest.CellphoneNumber, "cellphoneNumber");

            if (inputRequest.ProductIdList != null && inputRequest.ProductIdList.Any())
            {
                queryString.Add("productIdList", string.Join("&productIdList=", inputRequest.ProductIdList));
            }
            return queryString;
        }
    }
}
