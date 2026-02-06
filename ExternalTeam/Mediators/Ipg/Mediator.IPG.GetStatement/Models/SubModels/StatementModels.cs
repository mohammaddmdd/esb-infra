using System.Xml.Serialization;

namespace Mediator.IPG.GetStatement.Models.SubModels
{
    [XmlRoot(ElementName = "anyType", Namespace = "http://gateway.fanap.co.ir/")]
    [XmlType(TypeName = "Statement")]
    public class AnyType
    {
        [XmlElement(ElementName = "Amount", Namespace = "http://gateway.fanap.co.ir/")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "Balance", Namespace = "http://gateway.fanap.co.ir/")]
        public string Balance { get; set; }
        [XmlElement(ElementName = "StatementDate", Namespace = "http://gateway.fanap.co.ir/")]
        public string StatementDate { get; set; }
        [XmlElement(ElementName = "Comment", Namespace = "http://gateway.fanap.co.ir/")]
        public string Comment { get; set; }
        [XmlElement(ElementName = "Type", Namespace = "http://gateway.fanap.co.ir/")]
        public int? Type { get; set; }        
        [XmlElement(ElementName = "MainType", Namespace = "http://gateway.fanap.co.ir/")]
        public string MainType { get; set; }
    }

    public class ResultStatement
    {
        public string Amount { get; set; }
        public string Balance { get; set; }
        public string StatementDate { get; set; }
        public string Comment { get; set; }
        public int? Type { get; set; }
        public string MainType { get; set; }

        public static ResultStatement Set(AnyType response)
        {
            if (response is null)
                return null;

            return new ResultStatement()
            {
                Amount = response.Amount,
                Balance = response.Balance,
                Comment = response.Comment,
                MainType = response.MainType,
                StatementDate = response.StatementDate,
                Type = response.Type
            };
        }
    }
}
