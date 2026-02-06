
namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Models
{

    public class BillPaymentResultTestModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }

    }
}