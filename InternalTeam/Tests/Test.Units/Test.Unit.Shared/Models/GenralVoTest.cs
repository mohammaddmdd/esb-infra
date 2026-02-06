using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Test.Unit.Shared.Models
{
    [XmlType("com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class GeneralVO
    {
        public string rsCode { get; set; }
        public string transactionCode { get; set; }
        public otherValues otherValues { get; set; }
        public string errorMessage { get; set; }
        public string responseTimeMillis { get; set; }
        public string requestDateTime { get; set; }
        public string responseDateTime { get; set; }

        public static string GeneralVOSerialize(GeneralVO value)
        {
            if (value == null)
            {
                return string.Empty;
            }
            try
            {
                var xmlserializer = new XmlSerializer(typeof(GeneralVO));
                var stringWriter = new StringWriter();
                using (var writer = XmlWriter.Create(stringWriter))
                {
                    xmlserializer.Serialize(writer, value);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred", ex);
            }
        }
    }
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

        }
    }
