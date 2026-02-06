using System.Xml.Serialization;

namespace Mediator.Ipg.GetCardInformationToSheba
{

    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://gateway.fanap.co.ir/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://gateway.fanap.co.ir/", IsNullable = false)]
    public partial class ActionResult
    {

        private bool isSuccessField;

        private string resultDataField;

        private string messageField;

        private long seqNumberField;

        private long refrenceNumberField;

        private string transDateField;

        private string resultField;

        /// <remarks/>
        public bool IsSuccess
        {
            get
            {
                return this.isSuccessField;
            }
            set
            {
                this.isSuccessField = value;
            }
        }

        /// <remarks/>
        public string ResultData
        {
            get
            {
                return this.resultDataField;
            }
            set
            {
                this.resultDataField = value;
            }
        }

        /// <remarks/>
        public string Message
        {
            get
            {
                return this.messageField;
            }
            set
            {
                this.messageField = value;
            }
        }

        /// <remarks/>
        public long SeqNumber
        {
            get
            {
                return this.seqNumberField;
            }
            set
            {
                this.seqNumberField = value;
            }
        }

        /// <remarks/>
        public long RefrenceNumber
        {
            get
            {
                return this.refrenceNumberField;
            }
            set
            {
                this.refrenceNumberField = value;
            }
        }

        /// <remarks/>
        public string TransDate
        {
            get
            {
                return this.transDateField;
            }
            set
            {
                this.transDateField = value;
            }
        }

        /// <remarks/>
        public string Result
        {
            get
            {
                return this.resultField;
            }
            set
            {
                this.resultField = value;
            }
        }
    }


}



