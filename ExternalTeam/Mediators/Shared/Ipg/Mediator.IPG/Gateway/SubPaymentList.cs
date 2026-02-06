using System.Collections.Generic;
using IPG.CommonLibrary.InfoObject;
namespace IPG.Gateway
{
    public class SubPaymentList
    {
        private List<SubPayment> _subPayments;
        public List<SubPayment> SubPayments 
        {
            get { return _subPayments; }
            set { _subPayments = value; }
        }
    }
}
