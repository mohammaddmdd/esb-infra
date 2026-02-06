using System.Collections.Generic;

namespace IPG.CommonLibrary.InfoObject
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
