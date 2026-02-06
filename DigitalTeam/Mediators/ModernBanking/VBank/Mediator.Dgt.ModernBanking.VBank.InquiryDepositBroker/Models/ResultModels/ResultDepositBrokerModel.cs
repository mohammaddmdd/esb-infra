using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.ResultModels
{
    public class ResultDepositBroker
    {
        public long? UniqueNumber { get; set; }

        public long? RecordVersion { get; set; }

        public string CreateDate { get; set; }

        public string DepositNumber { get; set; }

        public string Iban { get; set; }

        public long? Status { get; set; }

        public string BlockTime { get; set; }

        public decimal? BlockedAmount { get; set; }

        public long? PlanUniqueNumber { get; set; }

        public string PlanName { get; set; }

        public string PlanDescription { get; set; }

        public long? PlanRecordStatus { get; set; }

        public long? PlanCancelType { get; set; }

        public long? BrokerPermission { get; set; }

        public decimal? BrokerTransferAmount { get; set; }

        public string NationalCode { get; set; }

        public static ResultDepositBroker Create(ResponseDepositBroker data)
        {
            if (data == null)
                return null;

            return new ResultDepositBroker()
            {
                BlockedAmount = data.BlockedAmount,
                BlockTime = data.BlockTime,
                BrokerPermission = data.BrokerPermission,
                BrokerTransferAmount = data.BrokerTransferAmount,
                CreateDate = data.CreateDate,
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                PlanCancelType = data.PlanCancelType,
                PlanDescription = data.PlanDescription,
                PlanName = data.PlanName,
                PlanRecordStatus = data.PlanRecordStatus,
                PlanUniqueNumber = data.PlanUniqueNumber,
                RecordVersion = data.RecordVersion,
                Status = data.Status,
                UniqueNumber = data.UniqueNumber,
                NationalCode = data.NationalCode
            };
        }
    }
}
