using System;
using System.Text;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentCheckAccountRM : ReturnMessage
    {                        
        private string _installationNumber;
        private string _destCardHolderName;
        private string _destCardHolderFamily;
        private string _remainingAmount;
        private string _shivaCode;        

        public new static InstallmentCheckAccountRM FromXML(string value)
        {
            try
            {                
                var result = Serializer.DeserializeObject<InstallmentCheckAccountRM>(value);
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static byte[] UTF8StringToByteArray(string str)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            byte[] buffer = encoding.GetBytes(str);
            return buffer;
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new System.NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new System.NotImplementedException();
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
    }
}