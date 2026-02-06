
namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models.SubModels
{
    public class HokmByIdChequeResult
    {
        public long? Amount { get; set; }

        public string BankName { get; set; }

        public long? Bankcode { get; set; }

        public long? HokmId { get; set; }

        public string HokmIdFormat { get; set; }

        public string HokmStatus { get; set; }

        public string HokmStatusName { get; set; }

        public long? IdCheque { get; set; }

        public string LastModifyDateTimeShamsi { get; set; }

        public string MaskedIBAN { get; set; }

        public long? NationalId { get; set; }

        public long? PersonType { get; set; }

        public string PersonTypeName { get; set; }

        public string RequestBlockingDateShamsi { get; set; }

        public string RequestUnblockingDateShamsi { get; set; }

        public long? WorkId { get; set; }

        public static HokmByIdChequeResult Set(HokmByIdCheque hokmByIdCheque)
        {
            if (hokmByIdCheque is null)
                return null;

            return new HokmByIdChequeResult
            {
                Amount = hokmByIdCheque.Amount,
                MaskedIBAN = hokmByIdCheque.MaskedIBAN,
                Bankcode = hokmByIdCheque.Bankcode,
                BankName = hokmByIdCheque.BankName,
                HokmStatusName = hokmByIdCheque.HokmStatusName,
                HokmId=hokmByIdCheque.HokmId,
                HokmIdFormat=hokmByIdCheque.HokmIdFormat,
                HokmStatus=hokmByIdCheque.HokmStatus,
                IdCheque=hokmByIdCheque.IdCheque,
                LastModifyDateTimeShamsi=hokmByIdCheque.LastModifyDateTimeShamsi,
                NationalId=hokmByIdCheque.NationalId,
                PersonType=hokmByIdCheque.PersonType,
                PersonTypeName=hokmByIdCheque.PersonTypeName,
                RequestBlockingDateShamsi=hokmByIdCheque.RequestBlockingDateShamsi,
                RequestUnblockingDateShamsi=hokmByIdCheque.RequestUnblockingDateShamsi,
                WorkId=hokmByIdCheque.WorkId

            };
        }
    }
}
