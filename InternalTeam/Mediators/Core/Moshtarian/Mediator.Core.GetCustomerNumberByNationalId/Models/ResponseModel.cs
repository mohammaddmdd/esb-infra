using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.GetCustomerNumberByNationalId
{

  

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class GeneralVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

        // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
        public partial class otherValues
        {
            public string GetValue(string name)
            {
                return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                    ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                    : "";
            }
            private otherValuesEntry[] entryField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("entry")]
            public otherValuesEntry[] entry
            {
                get
                {
                    return this.entryField;
                }
                set
                {
                    this.entryField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class otherValuesEntry
        {

            private string[] stringField;

            private object nullField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("string")]
            public string[] @string
            {
                get
                {
                    return this.stringField;
                }
                set
                {
                    this.stringField = value;
                }
            }

            /// <remarks/>
            public object @null
            {
                get
                {
                    return this.nullField;
                }
                set
                {
                    this.nullField = value;
                }
            }
        }

      

        [XmlRoot(ElementName = "entry")]
        public class Entry
        {
            [XmlElement(ElementName = "string")]
            public List<string> String { get; set; }
        }

}
