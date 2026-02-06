using System.Xml.Serialization;

namespace Mediator.Ex.Newspaper.GetIdDescription.Models.SubModels
{
    public class DescriptionResponse
    {
        [XmlElement("id")]
        public string Id { get; set; }

        [XmlElement("fn")]
        public string Fn { get; set; }

    }
    public class Description
    {
        public string Id { get; set; }

        public string Fn { get; set; }

        public static Description Create(DescriptionResponse response)
        {
            if (response == null)

                return null;

            return new Description
            {
                Id = response.Id,
                Fn = response.Fn
            };

        }
    }
}

