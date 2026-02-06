using Mediator.Ex.Pod.PodTransfer.Helper;
using Mediator.Ex.Pod.PodTransfer.Models.InputRequestModels;

namespace Mediator.Ex.Pod.PodTransfer.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequestBase inputRequest, string podWallet ,string detailType)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "amount" , inputRequest.Amount},
                { "toolCode" , inputRequest.ToolCode},
                { "toolId" , inputRequest.ToolId},
                { "uniqueId" , inputRequest.TransactionId},
                { "wallet" , podWallet}
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "srcUserId", inputRequest.SrcUserId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "description", inputRequest.Description);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "srcDepositNumber", inputRequest.SrcDepositNumber);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "srcToolCode", inputRequest.SrcToolCode);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "srcToolId", inputRequest.SrcToolId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "detailType", detailType);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "paymentId", inputRequest.PaymentId);

            return queryString;
        }

        public static List<KeyValuePair<string, string>> Create(InputRequestBase inputRequest, string requestTransactionId, string extraInfo, string podWallet,string detailType)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("amount", inputRequest.Amount),
                new KeyValuePair<string, string>("toolCode", inputRequest.ToolCode),
                new KeyValuePair<string, string>("toolId", inputRequest.ToolId),
                new KeyValuePair<string, string>("uniqueId", requestTransactionId),
                new KeyValuePair<string, string>("wallet", podWallet),

            });
            if (!string.IsNullOrWhiteSpace(inputRequest.SrcUserId))
                urlEncodedParams.Add(new KeyValuePair<string, string>("srcUserId", inputRequest.SrcUserId));

            if (!string.IsNullOrWhiteSpace(inputRequest.Description))
                urlEncodedParams.Add(new KeyValuePair<string, string>("description", inputRequest.Description));

            if (!string.IsNullOrWhiteSpace(inputRequest.SrcDepositNumber))
                urlEncodedParams.Add(new KeyValuePair<string, string>("srcDepositNumber", inputRequest.SrcDepositNumber));

            if (!string.IsNullOrWhiteSpace(inputRequest.SrcToolCode))
                urlEncodedParams.Add(new KeyValuePair<string, string>("srcToolCode", inputRequest.SrcToolCode));

            if (!string.IsNullOrWhiteSpace(inputRequest.SrcToolId))
                urlEncodedParams.Add(new KeyValuePair<string, string>("srcToolId", inputRequest.SrcToolId));

            if (!string.IsNullOrWhiteSpace(detailType))
                urlEncodedParams.Add(new KeyValuePair<string, string>("detailType", detailType));

            if (!string.IsNullOrWhiteSpace(inputRequest.PaymentId))
                urlEncodedParams.Add(new KeyValuePair<string, string>("paymentId", inputRequest.PaymentId));

            if (!string.IsNullOrWhiteSpace(extraInfo))
                urlEncodedParams.Add(new KeyValuePair<string, string>("extraInfo", extraInfo));

            return urlEncodedParams;
        }

        //public static List<KeyValuePair<string, string>> Create(InputRequestVersion inputRequest, string requestTransactionId, string podWallet)
        //{
        //    if (inputRequest == null)
        //        return null;

        //    var urlEncodedParams = new List<KeyValuePair<string, string>>();
        //    urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
        //    {
        //        new KeyValuePair<string, string>("amount", inputRequest.Amount),
        //        new KeyValuePair<string, string>("toolCode", inputRequest.ToolCode),
        //        new KeyValuePair<string, string>("toolId", inputRequest.ToolId),
        //        new KeyValuePair<string, string>("uniqueId", requestTransactionId),
        //        new KeyValuePair<string, string>("wallet", podWallet),

        //    });
        //    if (!string.IsNullOrWhiteSpace(inputRequest.SrcUserId))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("srcUserId", inputRequest.SrcUserId));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.Description))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("description", inputRequest.Description));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.SrcDepositNumber))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("srcDepositNumber", inputRequest.SrcDepositNumber));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.SrcToolCode))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("srcToolCode", inputRequest.SrcToolCode));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.SrcToolId))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("srcToolId", inputRequest.SrcToolId));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.DetailType))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("detailType", inputRequest.DetailType));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.PaymentId))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("paymentId", inputRequest.PaymentId));

        //    if (!string.IsNullOrWhiteSpace(inputRequest.ExtraInfo))
        //        urlEncodedParams.Add(new KeyValuePair<string, string>("extraInfo", inputRequest.ExtraInfo));

        //    return urlEncodedParams;
        //}
    }
}