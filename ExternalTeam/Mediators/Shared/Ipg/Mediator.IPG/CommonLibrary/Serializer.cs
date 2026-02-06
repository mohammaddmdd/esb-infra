using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Fanap.IPG.Common;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace IPG.CommonLibrary
{
    public class Serializer
    {
        public static string UTF8ByteArrayToString(byte[] buffer)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            string constructedString = encoding.GetString(buffer);
            return (constructedString);
        }
        public static byte[] UTF8StringToByteArray(string str)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            byte[] buffer = encoding.GetBytes(str);
            return buffer;
        }
        public static string ASCIIByteArrayToString(byte[] buffer)
        {
            ASCIIEncoding encoding = new ASCIIEncoding();
            string constructedString = encoding.GetString(buffer);
            return (constructedString);
        }
        public static byte[] ASCIIStringToByteArray(string str)
        {
            ASCIIEncoding encoding = new ASCIIEncoding();
            byte[] buffer = encoding.GetBytes(str);
            return buffer;
        }

        public static string SerializeObject<T>(T obj)
        {
            try
            { 
                string xmlString = null;
                MemoryStream memoryStream = new MemoryStream();
                XmlSerializer xs = new XmlSerializer(typeof(T));
                XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
                xs.Serialize(xmlTextWriter, obj);
                memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                xmlString = UTF8ByteArrayToString(memoryStream.ToArray()); 
                return xmlString;
            }
            catch (Exception ex)
			{
				StaticLogger.Logger.Error(ex, ex.Message);
				return string.Empty;
			}
		}

        public static T DeserializeObject<T>(string xml)
        {
			try {
				xml = xml.Replace(" xmlns=\"http://fanap.com/response-schema.xsd\"", "");
				XmlSerializer xs = new XmlSerializer(typeof (T));
				MemoryStream memoryStream = new MemoryStream(UTF8StringToByteArray(xml));
				return (T) xs.Deserialize(memoryStream);
			}
			catch(Exception ex) {
				ex.Data.Add("xmlMessage",xml);
				throw;
			}
        }

		public static bool ValidateXmlString(String xmlString)
		{
			bool result = false;
			TextReader txtreader = new StringReader(xmlString);
			XmlReader reader = XmlReader.Create(txtreader);
			try
			{
				while (reader.Read()) { }
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
    }
}
