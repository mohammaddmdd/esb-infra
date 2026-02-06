using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentRM:ReturnMessage
    {
        private string _trk2;
        private string _cardNumber;
        private string _installationNumber;
        private string _destCardHolderName;
        private string _destCardHolderFamily;
        private string _remainingAmount;
        private string _shivaCode;
        //private string _destCardHolderRemainingAmount;
        // private string _amount;

        public new static InstallmentRM FromXML(string value)
        {
            try
            {
                var result = Serializer.DeserializeObject<InstallmentRM>(value);
                return result;
            }
            catch (Exception)
            {                
                return null;
            }
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new System.NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new System.NotImplementedException();
        }

        public string Trk2
        {
            get { return _trk2; }
            set { _trk2 = value; }
        }

        public string CardNumber
        {
            get { return _cardNumber; }
            set { _cardNumber = value; }
        }
        public string InstallationNumber
        {
            get { return _installationNumber; }
            set { _installationNumber = value; }
        }

        public string DestCardHolderName
        {
            get { return _destCardHolderName; }
            set { _destCardHolderName = value; }
        }

        public string DestCardHolderFamily
        {
            get { return _destCardHolderFamily; }
            set { _destCardHolderFamily = value; }
        }
        public string RemainingAmount
        {
            get { return _remainingAmount; }
            set { _remainingAmount = value; }
        }
        public string ShivaCode
        {
            get { return _shivaCode; }
            set { _shivaCode = value; }
        }
        //public string DestCardHolderRemainingAmount
        //{
        //    get { return _destCardHolderRemainingAmount; }
        //    set { _destCardHolderRemainingAmount = value; }
        //}
        //public string Amount
        //{
        //    get { return _amount; }
        //    set { _amount = value; }
        //}
    }
}