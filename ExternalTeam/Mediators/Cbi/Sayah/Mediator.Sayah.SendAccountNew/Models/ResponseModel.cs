namespace Mediator.Sayah.SendAccountNew.Models
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
        public class Envelope
        {

            private EnvelopeBody bodyField;

            /// <remarks/>
            public EnvelopeBody Body
            {
                get
                {
                    return this.bodyField;
                }
                set
                {
                    this.bodyField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public class EnvelopeBody
        {

            private SendAccountNewResponse sendAccountNewResponseField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://tempuri.org/")]
            public SendAccountNewResponse SendAccountNewResponse
            {
                get
                {
                    return this.sendAccountNewResponseField;
                }
                set
                {
                    this.sendAccountNewResponseField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://tempuri.org/", IsNullable = false)]
        public class SendAccountNewResponse
        {

            private SendAccountNewResponseSendAccountNewResult sendAccountNewResultField;

            /// <remarks/>
            public SendAccountNewResponseSendAccountNewResult SendAccountNewResult
            {
                get
                {
                    return this.sendAccountNewResultField;
                }
                set
                {
                    this.sendAccountNewResultField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://tempuri.org/")]
        public class SendAccountNewResponseSendAccountNewResult
        {

            private ErrorsError[] errorsField;

            private bool hasErrorField;

            private bool returnValueField;

            /// <remarks/>
            [System.Xml.Serialization.XmlArrayAttribute(Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
            [System.Xml.Serialization.XmlArrayItemAttribute("Error", IsNullable = false)]
            public ErrorsError[] Errors
            {
                get
                {
                    return this.errorsField;
                }
                set
                {
                    this.errorsField = value;
                }
            }

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
            public bool HasError
            {
                get
                {
                    return this.hasErrorField;
                }
                set
                {
                    this.hasErrorField = value;
                }
            }

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute(Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
            public bool ReturnValue
            {
                get
                {
                    return this.returnValueField;
                }
                set
                {
                    this.returnValueField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public class ErrorsError
        {

            private byte errorCdField;

            private string errorDscField;

            /// <remarks/>
            public byte ErrorCd
            {
                get
                {
                    return this.errorCdField;
                }
                set
                {
                    this.errorCdField = value;
                }
            }

            /// <remarks/>
            public string ErrorDsc
            {
                get
                {
                    return this.errorDscField;
                }
                set
                {
                    this.errorDscField = value;
                }
            }
        }

        /// <remarks/>
        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract", IsNullable = false)]
        public class Errors
        {

            private ErrorsError[] errorField;

            /// <remarks/>
            [System.Xml.Serialization.XmlElementAttribute("Error")]
            public ErrorsError[] Error
            {
                get
                {
                    return this.errorField;
                }
                set
                {
                    this.errorField = value;
                }
            }
        }
}