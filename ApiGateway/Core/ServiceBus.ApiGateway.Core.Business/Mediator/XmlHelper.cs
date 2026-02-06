using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.Core.Business.Mediator
{
    public static class XmlHelper
    {
        public static T CreateInstanceFromXml<T>(byte[] inputArray, bool keepNamespaces = false)
        {
            return GetInstanceFromXml<T>(XElement.Load(new MemoryStream(inputArray)), keepNamespaces);
        }

        public static string GetXmlPropValue(this XContainer element, string propName)
        {
            
            var res = element.Descendants().SingleOrDefault(n => n.Name.LocalName == propName)?.Value;
            return res.ToSafeString();
        }

        private static T GetInstanceFromXml<T>(XContainer element, bool keepNamespaces)
        {
            var currentT = typeof(T);
            var xmlBody = element.Descendants()
                .Single(n => n.Name.LocalName == currentT.Name);

            var reader = new XmlTextReader(new StringReader(xmlBody.ToString()));

            if (!keepNamespaces)
                reader.Namespaces = false;

            var serializer = keepNamespaces ?
                new XmlSerializer(currentT, xmlBody.GetDefaultNamespace().NamespaceName) :
                new XmlSerializer(currentT);

            return (T)serializer.Deserialize(reader);
        }
        public static T CreateInstanceFromXml<T>(string input, bool keepNamespaces = false)
        {
            return GetInstanceFromXml<T>(XElement.Load(new StringReader(input)), keepNamespaces);
        }
        //public static T CreateInstanceFromXml<T>(XDocument xdoc)
        //{
        //    Type currentT = typeof(T);
        //    var xmlSoapBody = xdoc.Document.Descendants().SingleOrDefault(x => x.Name.LocalName == currentT.Name);
        //    if (xmlSoapBody == null)
        //        throw new Exception($"no node is found for type: {currentT.Name}");

        //    var serializer = new XmlSerializer(currentT, xmlSoapBody.GetDefaultNamespace().NamespaceName);
        //    T responseObj = (T)serializer.Deserialize(xmlSoapBody.CreateReader());
        //    return responseObj;
        //}

        public async static Task<T> GetXmlPropValue<T>(byte[] bodyBytes, string propName) //where T : class, new()
        {
            var result = default(T);
            var xmlElement = XElement.Load(new MemoryStream(bodyBytes));
            var propertyXml = xmlElement.Descendants().SingleOrDefault(n => n.Name.LocalName == propName);
            if (propertyXml != null)
                result = await propertyXml.ToString().XmlDeserialize<T>();
            return result;
        }
    }
}
