
using System.Xml.Serialization;

namespace XmlFileProcessor
{

    [XmlRoot(ElementName = "xmlResult")]
    public class Xml
    {
        [XmlElement(ElementName = "users")]
        public Users Users { get; set; }
    }

    [XmlRoot(ElementName = "users")]
    public class Users
    {
        [XmlElement(ElementName = "user")]
        public List<User> UserList { get; set; }
    }

    [XmlRoot(ElementName = "user")]
    public class User
    {
        [XmlElement(ElementName = "id")] //
        public string Id { get; set; }
        [XmlElement(ElementName = "firstName")] //
        public string FirstName { get; set; }
        [XmlElement(ElementName = "lastName")] //
        public string LastName { get; set; }
        [XmlElement(ElementName = "nationalCode")] //
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "phoneNumber")] //
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "fatherName")] //
        public string FatherName { get; set; }
        [XmlElement(ElementName = "education")] //
        public string Education { get; set; }
        [XmlElement(ElementName = "id1")] //
        public string id1 { get; set; }
        [XmlElement(ElementName = "firstName1")] //
        public string firstName1 { get; set; }
        [XmlElement(ElementName = "lastName1")] //
        public string lastName1 { get; set; }
        [XmlElement(ElementName = "nationalCode1")] //
        public string nationalCode1 { get; set; }
        [XmlElement(ElementName = "phoneNumber1")] //
        public string phoneNumber1 { get; set; }
        [XmlElement(ElementName = "fatherName1")] //
        public string fatherName1 { get; set; }
        [XmlElement(ElementName = "education1")] //
        public string education1 { get; set; }
        [XmlElement(ElementName = "id2")] //
        public string id2 { get; set; }
        [XmlElement(ElementName = "firstName2")] //
        public string firstName2 { get; set; }
        [XmlElement(ElementName = "lastName2")] //
        public string lastName2 { get; set; }
        [XmlElement(ElementName = "nationalCode2")] //
        public string nationalCode2 { get; set; }
        [XmlElement(ElementName = "phoneNumber2")] //
        public string phoneNumber2 { get; set; }
        [XmlElement(ElementName = "fatherName2")] //
        public string fatherName2 { get; set; }
        [XmlElement(ElementName = "education2")] //
        public string education2 { get; set; }
    }
}
