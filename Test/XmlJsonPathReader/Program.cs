using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Formatting = Newtonsoft.Json.Formatting;

namespace XmlJsonPathReader
{
    #region Class

    public class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Address Address { get; set; }
    }

    public class Address
    {
        public int Id { get; set; }
        public string Location { get; set; }
    }

    public class UserProfile
    {
        public string Mobile { get; set; }
        public string NationalId { get; set; }
        public List<Address> Addresses { get; set; }

    }

    public class Education
    {
        public string UnivercityName { get; set; }
        public int Grade { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public UserProfile UserProfile { get; set; }
        public Education Education { get; set; }
        public List<Order> Orders { get; set; }
        public static User CreateUser(int n)
        {
            var user = new User
            {
                Id = 1 * n,
                Name = "omid",
                LastName = "kashfi",
                UserProfile = new UserProfile
                {
                    Mobile = "09127235099",
                    NationalId = "2300942488",
                    Addresses = new List<Address>
                    {
                        new Address{Id=10*n,Location="IRAN"},
                        new Address{Id=20*n,Location="USA"},
                        new Address{Id=30*n,Location="Tehran"},
                        new Address{Id=40*n,Location="Tabriz"}
                    }
                }
                ,
                Orders = new List<Order>
                {
                    new Order{Id=100*n,Name="Order100",Address=new Address{Id=1000,Location="Kish100"}},
                    new Order{Id=200*n,Name="Order200",Address=new Address{Id=1000,Location="Kish200"}},
                    new Order{Id=300*n,Name="Order300",Address=new Address{Id=1000,Location="Kish300"}}
                },
                Education = new Education
                {
                    Grade = 20 * n,
                    UnivercityName = "Azad"
                }
            };
            return user;
        }
    }


    public class t
    {
        [XmlRoot(ElementName = "Address")]
        public class Address
        {
            [XmlElement(ElementName = "Id")]
            public string Id { get; set; }
            [XmlElement(ElementName = "Location")]
            public string Location { get; set; }
        }

        [XmlRoot(ElementName = "Addresses")]
        public class Addresses
        {
            [XmlElement(ElementName = "Address")]
            public List<Address> Address { get; set; }
        }

        [XmlRoot(ElementName = "UserProfile")]
        public class UserProfile
        {
            [XmlElement(ElementName = "Mobile")]
            public string Mobile { get; set; }
            [XmlElement(ElementName = "NationalId")]
            public string NationalId { get; set; }
            [XmlElement(ElementName = "Addresses")]
            public Addresses Addresses { get; set; }
        }

        [XmlRoot(ElementName = "Education")]
        public class Education
        {
            [XmlElement(ElementName = "UnivercityName")]
            public string UnivercityName { get; set; }
            [XmlElement(ElementName = "Grade")]
            public string Grade { get; set; }
        }

        [XmlRoot(ElementName = "Order")]
        public class Order
        {
            [XmlElement(ElementName = "Id")]
            public string Id { get; set; }
            [XmlElement(ElementName = "Name")]
            public string Name { get; set; }
            [XmlElement(ElementName = "Address")]
            public Address Address { get; set; }
        }

        [XmlRoot(ElementName = "Orders")]
        public class Orders
        {
            [XmlElement(ElementName = "Order")]
            public List<Order> Order { get; set; }
        }

        [XmlRoot(ElementName = "User")]
        public class User
        {
            [XmlElement(ElementName = "Id")]
            public string Id { get; set; }
            [XmlElement(ElementName = "Name")]
            public string Name { get; set; }
            [XmlElement(ElementName = "LastName")]
            public string LastName { get; set; }
            [XmlElement(ElementName = "UserProfile")]
            public UserProfile UserProfile { get; set; }
            [XmlElement(ElementName = "Education")]
            public Education Education { get; set; }
            [XmlElement(ElementName = "Orders")]
            public Orders Orders { get; set; }
            [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Xsi { get; set; }
            [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Xsd { get; set; }
        }

    }

    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            // dic key is Selector value is final object Name
            var dicJson = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"orders[*].id","Order"},
                {"userprofile.mobile","MobileNum"},
                {"userprofile.nationalid","Nid"},
                {"id","UniqId"},
                {"lastname","Name"},
                {"orders","Orders"},
                {"education.grade","Grade"},
                {"userprofile","Profile"}
            };

            TestJson(dicJson);

            var dicXml = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                //{"orders.order[*].id","Order"},
                //{"userprofile.mobile","MobileNum"},
                //{"userprofile.nationalid","Nid"},
                //{"id","UniqId"},
                //{"lastname","Name"},
                //{"orders","Orders"},
                //{"education.grade","Grade"},
                {"body.getshetabcardinfo.clientinfo.usercredentials.username","username"}
            };

            //TestXml(dicXml);



            Console.ReadKey();
        }



        private static void TestJson(Dictionary<string, string> dic)
        {
            //var reqUser = User.CreateUser(1);
            //var reqUser1 = User.CreateUser(2);
            //var my = new List<User> { reqUser, reqUser1 };

            //var arrayReq = JsonConvert.SerializeObject(my);
            //var arrSerialize = GetSerializeByKeyFromJson(arrayReq, dic);
            //if (arrSerialize.IsSuccess)
            //    Console.WriteLine("Arr Success:\n" + arrSerialize.Result);
            //else
            //    Console.WriteLine("Arr Failed:\n" + arrSerialize.Result);

            //Console.WriteLine("***********************************************************************************");

            var reqUserObj = User.CreateUser(3);
            var objReq = JsonConvert.SerializeObject(reqUserObj);
            var objSerialize = GetSerializeByKeyFromJson(objReq, dic);
            if (objSerialize.IsSuccess)
                Console.WriteLine("Obj Success:\n" + objSerialize.Result);
            else
                Console.WriteLine("Obj Failed:\n" + objSerialize.Result);
        }


        private static void TestXml(Dictionary<string, string> dic)
        {

            var reqUser = User.CreateUser(1);
            var reqUser1 = User.CreateUser(2);
            var my = new List<User> { reqUser, reqUser1 };

            var xsSubmitArr = new XmlSerializer(typeof(List<User>));

            var strArr = string.Empty;

            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    xsSubmitArr.Serialize(writer, my);
                    strArr = sww.ToString();
                }
            }

            var jsonArr = strArr.XmlStringToJsonString();
            var arrSerialize = GetSerializeByKeyFromJson(jsonArr, dic,true); 
            if (arrSerialize.IsSuccess)
                Console.WriteLine("Arr Success:\n" + arrSerialize.Result);
            else
                Console.WriteLine("Arr Failed:\n" + arrSerialize.Result);

            Console.WriteLine("***********************************************************************************");

            var reqUserObj = User.CreateUser(3);
            var xsSubmit = new XmlSerializer(typeof(User));

            var strObj = string.Empty;

            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    xsSubmit.Serialize(writer, reqUserObj);
                    strObj = sww.ToString();
                }
            }

            strObj = @"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
   <soapenv:Header/>
   <soapenv:Body>
      <ws:getShetabCardInfo>
         <!--Optional:-->
         <clientInfo>
            <gateIndex>7889</gateIndex>
            <!--Optional:-->
            <gateType>INTRANET</gateType>
            <sequence>12345678</sequence>
            <!--Optional:-->
            <userCredentials>
               <!--Optional:-->
               <userName>dotin980724</userName>
               <!--Optional:-->
               <userPassword>dotin980724</userPassword>
            </userCredentials>
         </clientInfo>
         <!--Optional:-->
         <inquiryInfoRequest>
            <!--Optional:-->
            <acquiringInstitutionCountryCode>IRAN</acquiringInstitutionCountryCode>
            <!--Optional:-->
            <cardAcceptorCity>TEHRAN</cardAcceptorCity>
            <!--Optional:-->
            <cardAcceptorCityName>TEHRAN</cardAcceptorCityName>
            <!--Optional:-->
            <cardAcceptorCountry>IRAN</cardAcceptorCountry>
            <!--Optional:-->
            <cardAcceptorIdentificationCode>7889</cardAcceptorIdentificationCode>
            <!--Optional:-->
            <cardAcceptorName>TEHRAN</cardAcceptorName>
            <!--Optional:-->
            <cardAcceptorState>TEHRAN</cardAcceptorState>
            <cardCapturable>false</cardCapturable>
            <!--Optional:-->
            <cardEntryMode>MANUALLY_ENTERED</cardEntryMode>
            <!--Optional:-->
            <clientIP>10.20.12.73</clientIP>
            <!--Optional:-->
            <clientPhoneNumber>0912111111</clientPhoneNumber>
            <!--Optional:-->
            <confirmType>STATIC_PIN</confirmType>
            <!--Optional:-->
            <contactInformation>09122846750</contactInformation>
            <!--Optional:-->
            <cryptographyMethod>CHANNEL_ENCRYPTION</cryptographyMethod>
            <!--Optional:-->
            <cryptographyType>PKI_ALGORITHM_USED</cryptographyType>
            <!--Optional:-->
            <currency>IRR</currency>
            <destinationCardNumber>5892101038910408</destinationCardNumber>
            <!--Optional:-->
            <merchantCategoryCode>6012</merchantCategoryCode>
            <!--Optional:-->
            <messageAuthenticationType>NOT_USED</messageAuthenticationType>
            <!--Optional:-->
            <networkCommunicationType>OPEN_NETWORK</networkCommunicationType>
            <!--Optional:-->
            <osName>as</osName>
            <!--Optional:-->
            <osVersion>aa</osVersion>
            <!--Optional:-->
            <pinEntryMode>PIN_NOT_ENTERED</pinEntryMode>
            <!--Optional:-->
            <pointOfServiceCondition>NORMAL</pointOfServiceCondition>
            <!--Optional:-->
            <pointOfServiceLanguage>FARSI</pointOfServiceLanguage>
            <pointOfServicePINcaptureLength>12</pointOfServicePINcaptureLength>
            <!--Optional:-->
            <postalCode>1475773561</postalCode>
            <!--Optional:-->
            <rrn>020e3f17-5e9c-47fa-8e25-1fc3da5955aa</rrn>
            <sourceCardNumber>5892101206171270</sourceCardNumber>
            <!--Optional:-->
            <terminalIdentification>7889</terminalIdentification>
            <transactionDate>13980807</transactionDate>
            <transactionTime>1215</transactionTime>
         </inquiryInfoRequest>
      </ws:getShetabCardInfo>
   </soapenv:Body>
</soapenv:Envelope>";
            var json = strObj.XmlStringToJsonString();
            var objSerialize = GetSerializeByKeyFromJson(json, dic,true);
            if (objSerialize.IsSuccess)
                Console.WriteLine("Obj Success:\n" + objSerialize.Result);
            else
                Console.WriteLine("Obj Failed:\n" + objSerialize.Result);
        }

        private static (bool IsSuccess, string Result) GetSerializeByKeyFromJson(string serialData, IDictionary<string, string> dic,bool fromXml=false)
        {
            JContainer json;
            var isArrayInput = false;
            serialData = Regex.Replace(serialData, @"\s+", "");
            if (serialData.StartsWith("["))
            {
                json = serialData.ToSafeJArray();
                isArrayInput = true;
            }
            else
            {
                json = serialData.ToSafeJObject();

                if (fromXml && json !=null &&  json.Children().Count() == 1 )
                {
                    if (json.First?.First is JArray castModel)
                    {
                        json = castModel;
                        isArrayInput = true;
                    }
                }
            }

            if (json == null)
                return (false, "bad Json");

            var resultDic = new Dictionary<string, object>();
            var errorKey = string.Empty;
            try
            {
                foreach (var item in dic)
                {
                    var key = $"{(isArrayInput ? "[*]." : "")}{item.Key}";
                    if (isArrayInput || item.Key.Contains("*"))
                    {
                        var values = json.SelectTokens(key);
                        if (values == null || !values.Any())
                        {
                            errorKey = item.Key;
                            break;
                        }
                        resultDic.Add(item.Value, values);
                    }
                    else
                    {
                        var value = json.SelectToken(key);
                        if (value == null)
                        {
                            errorKey = item.Key;
                            break;
                        }
                        resultDic.Add(item.Value, value);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return (false, "BadKey");
            }

            if (!string.IsNullOrEmpty(errorKey) || !resultDic.Any())
                return (false, errorKey);

            try
            {
                var o = new JObject();
                foreach (var d in resultDic)
                    o.Add(d.Key, JToken.FromObject(d.Value));

                return (true, o.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return (false, "BadValue");
            }
        }

    }

    public static class Helper
    {
        public static void PropertiesSafeToLower(this JObject jsonObject)
        {
            var properties = jsonObject.Properties().ToList();
            foreach (var property in properties)
            {
                switch (property.Value.Type)
                {
                    case JTokenType.Object:
                        PropertiesSafeToLower((JObject)property.Value);
                        break;
                    case JTokenType.Array:
                        {
                            var arr = JArray.Parse(property.Value.ToString());
                            foreach (var pr in arr)
                            {
                                PropertiesSafeToLower((JObject)pr);
                            }

                            property.Value = arr;
                            break;
                        }
                }
                property.Replace(new JProperty(property.Name.ToLower(), property.Value));
            }
        }

        public static JObject ToSafeJObject(this string serialData, bool toLowerKeys = true)
        {
            try
            {
                var o = JObject.Parse(serialData);
                if (toLowerKeys)
                    o.PropertiesSafeToLower();
                return o;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static JArray ToSafeJArray(this string serialData, bool toLowerKeys = true)
        {
            try
            {
                var arr = JArray.Parse(serialData);

                if (!toLowerKeys) return arr;

                foreach (var obj in arr)
                    ((JObject)obj).PropertiesSafeToLower();

                return arr;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static XElement RemoveXmlNamespacesToLower(this XElement xElement)
        {
            if (xElement.HasElements)
                return new XElement(xElement.Name.LocalName.ToLower(), xElement.Elements().Select(RemoveXmlNamespacesToLower));

            var element = new XElement(xElement.Name.LocalName.ToLower())
            {
                Value = xElement.Value
            };

            return element;
        }

        public static XDocument ToXDocumentRemoveRoot(this XElement xElement)
        {
            try
            {
                var x = XDocument.Load(xElement.CreateReader());
                XElement firstChild = x.Root.Elements().First();
                XDocument output = new XDocument(firstChild);



                return new XDocument(output);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public static string Serialize(object dataToSerialize)
        {
            if (dataToSerialize == null) return null;

            using (var stringWriter = new StringWriter())
            {
                var serializer = new XmlSerializer(dataToSerialize.GetType());
                serializer.Serialize(stringWriter, dataToSerialize);
                return stringWriter.ToString();
            }
        }

        public static T Deserialize<T>(string xmlText)
        {
            if (string.IsNullOrWhiteSpace(xmlText)) return default(T);

            using (var stringReader = new StringReader(xmlText))
            {
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(stringReader);
            }
        }

        public static string XmlStringToJsonString(this string xml)
        {
            try
            {
                var x = XElement.Parse(xml).RemoveXmlNamespacesToLower();
                return JsonConvert.SerializeXNode(x,Formatting.None,true);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }
    }
}

