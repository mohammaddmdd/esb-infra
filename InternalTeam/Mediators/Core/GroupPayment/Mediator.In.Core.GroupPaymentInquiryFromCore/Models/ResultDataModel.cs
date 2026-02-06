
using Mediator.In.Core.GroupPaymentInquiryFromCore.Common;
using Newtonsoft.Json;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Models
{
    public class ResultDataModel
    {

    }
    public class ResultDataModelRecord : ResultDataModel
    {
        public long? Amount { get; set; }
        public string FinalState { get; set; }
        public string FinalMessage { get; set; }
        public string Status { get; set; }
        public string TransactionType { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionDescription { get; set; }
        public string RefrenceNumber { get; set; }
        public string BranchCode { get; set; }
        public string DocumentNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankName { get; set; }
        public long? TransactionCommission { get; set; }
        public string ErrorDescription { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LineNumber { get; set; }
        public string EndToEndId { get; set; }
        public string DestinationIban { get; set; }
        public string UserReferenceNumber { get; set; }
        public static ResultDataModelRecord Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;
            else
            {
                var satnaCommission = responseModel.SatnaCommission.DecimalToLong();
                var payaCommission = responseModel.PayaCommission.DecimalToLong();
                return new ResultDataModelRecord
                {
                    Amount = responseModel.Amount.DecimalToLong(),
                    FinalState = responseModel.FinalStatusCode,
                    FinalMessage = responseModel.FinalStatusDesc,
                    Status = responseModel.TaskItemState,
                    TransactionType = responseModel.TransactionType,
                    TransactionDate = responseModel.TransactionDate,
                    TransactionDescription = responseModel.TransactionDescription,
                    RefrenceNumber = !string.IsNullOrEmpty(responseModel.RefrenceNumber) ? responseModel.RefrenceNumber :
                   !string.IsNullOrEmpty(responseModel.ReferenceNumber) ? responseModel.ReferenceNumber : null,
                    BranchCode = responseModel.BranchCode,
                    DocumentNumber = responseModel.DocumentNumber,
                    DestinationBankCode = responseModel.DestinationBankCode,
                    DestinationBankName = responseModel.DestinationBankName,
                    TransactionCommission = satnaCommission > 0 ? satnaCommission : payaCommission > 0 ? payaCommission : 0,
                    ErrorDescription = responseModel.Error_Description,
                    DestinationIban = responseModel.DestinationIban,
                    EndToEndId = responseModel.EndToEndId,
                    LineNumber = responseModel.LineNumber,
                    UserReferenceNumber = responseModel.UserReferenceNumber
                };
            }
        }

    }

    public class ResultDataModelBatch : ResultDataModel
    {
        public long? TotalCommissionAmount { get; set; }
        public long? TotalAmount { get; set; }
        public long? TotalValidAmount { get; set; }
        public long? TotalInternalAmount { get; set; }
        public long? TotalPayaAmount { get; set; }
        public long? TotalSatnaAmount { get; set; }
        public long? TotalValidTransactionCount { get; set; }
        public string RecordErrorList { get; set; }
        //  public string SuccessAndUnSuccessTotalAmount { get; set; }
        public long? TotalCommissionPayaAmount { get; set; }
        public long? TotalCommissionSatnaAmount { get; set; }
        public long? TotalCommissionInternalAmount { get; set; }
        public long? CountPaya { get; set; }
        public long? CountSatna { get; set; }
        public long? CountInternal { get; set; }

        //public string TotalUnSuccessPayaAmount { get; set; }
        //public string TotalUnSuccessSatnaAmount { get; set; }
        //public string TotalUnSuccessInternalAmount { get; set; }
        //public string TotalUnSuccessUnknownAmount { get; set; }
        //public string TotalWaitingAmount { get; set; }
        //public string TotalWaitingCount { get; set; }



        public static ResultDataModelBatch Create(ResponseModel responseModel, EsbTransactionInfo esbTransactionInfo)
        {
            if (responseModel == null)
                return null;
            else
            {
                var totalAmount = responseModel.TotalPayaAmount + responseModel.TotalSatnaAmount + responseModel.TotalInternalAmount;
                // var totalInvalidCoreSideAmount = responseModel.TotalUnSuccessPayaAmount.ToSafeDecimal() + responseModel.TotalUnSuccessSatnaAmount.ToSafeDecimal() + responseModel.TotalUnSuccessInternalAmount.ToSafeDecimal();
                return new ResultDataModelBatch
                {
                    TotalCommissionAmount = (responseModel.TotalPayaCommission + responseModel.TotalSatnaCommission + responseModel.TotalInternalCommission).DecimalToLong(),
                    TotalAmount = totalAmount.DecimalToLong(),
                    TotalInternalAmount = responseModel.TotalInternalAmount.DecimalToLong(),
                    TotalPayaAmount = responseModel.TotalPayaAmount.DecimalToLong(),
                    TotalSatnaAmount = responseModel.TotalSatnaAmount.DecimalToLong(),
                    TotalValidTransactionCount = responseModel.TotalValidCount.DecimalToLong(),
                    TotalValidAmount = responseModel.TotalValidAmount.DecimalToLong(),
                    //TotalUnSuccessPayaAmount = responseModel.TotalUnSuccessPayaAmount,
                    //TotalUnSuccessSatnaAmount = responseModel.TotalUnSuccessSatnaAmount,
                    //TotalUnSuccessInternalAmount = responseModel.TotalUnSuccessInternalAmount,
                    //TotalUnSuccessUnknownAmount = ( esbTransactionInfo.TotalAmount.ToSafeDecimal() - (totalValidAmount + totalInvalidCoreSideAmount)).ToSafeString(),
                    RecordErrorList = esbTransactionInfo.RecordErrorsList + responseModel.ErrorDesc,
                    // SuccessAndUnSuccessTotalAmount = esbTransactionInfo.TotalAmount,
                    TotalCommissionPayaAmount = responseModel.TotalPayaCommission.DecimalToLong(),
                    TotalCommissionSatnaAmount = responseModel.TotalSatnaCommission.DecimalToLong(),
                    TotalCommissionInternalAmount = responseModel.TotalInternalCommission.DecimalToLong(),
                    CountPaya = responseModel.CountPaya.DecimalToLong(),
                    CountSatna = responseModel.CountSatna.DecimalToLong(),
                    CountInternal = responseModel.CountInternal.DecimalToLong(),

                    //TotalWaitingAmount = responseModel.TotalWaitingAmount,
                    //TotalWaitingCount = responseModel.TotalWaitingCount
                };
            }
        }
    }
    public class ResultDataModelPaging : ResultDataModel
    {
        public List<ResultDataModelRecord> Result { get; set; }

        public static ResultDataModelPaging Create(List<ResponseModel> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
                return null;
            else
            {

                return new ResultDataModelPaging
                {
                    Result = responseModel?.Select(x => new ResultDataModelRecord
                    {
                        Amount = x.Amount.DecimalToLong(),
                        FinalState = x.FinalStatusCode,
                        FinalMessage = x.FinalStatusDesc,
                        Status = x.TaskItemState,
                        TransactionType = x.TransactionType,
                        TransactionDate = x.TransactionDate,
                        TransactionDescription = x.TransactionDescription,
                        RefrenceNumber = !string.IsNullOrEmpty(x.RefrenceNumber) ? x.RefrenceNumber :
                        !string.IsNullOrEmpty(x.ReferenceNumber) ? x.ReferenceNumber : null,
                        BranchCode = x.BranchCode,
                        DocumentNumber = x.DocumentNumber,
                        DestinationBankCode = x.DestinationBankCode,
                        DestinationBankName = x.DestinationBankName,
                        TransactionCommission = x.SatnaCommission.DecimalToLong() > 0 ? x.SatnaCommission.DecimalToLong() :
                        x.PayaCommission.DecimalToLong() > 0 ? x.PayaCommission.DecimalToLong() : 0,
                        ErrorDescription = x.Error_Description,
                        UserReferenceNumber = x.UserReferenceNumber,
                        EndToEndId = x.EndToEndId,
                        DestinationIban = x.DestinationIban,
                        LineNumber = x.LineNumber

                    }).ToList()

                };
            }
        }
    }
}
