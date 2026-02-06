using Fanap.IPG.Common;
using IPG.CommonLibrary;
using System;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentConfirmationRM : ReturnMessage
    {
        private string _trk2;
        private string _cardNumber;
        private string _installationNumber;
        private string _destCardHolderName;
        private string _destCardHolderFamily;
        private string _destCardHolderRemainingAmount;

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                InstallmentConfirmationRM result = Serializer.DeserializeObject<InstallmentConfirmationRM>(value);
                return result;
            }
            catch (Exception ex)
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
        public string DestCardHolderRemainingAmount
        {
            get { return _destCardHolderRemainingAmount; }
            set { _destCardHolderRemainingAmount = value; }
        }       
    }
}