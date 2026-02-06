namespace Mediator.Ex.Samat.Relationships.Calculate.Models.SubModels
{
    public class LegalPerson
    {
        public string LegalNin { get; set; }

        public string FullName { get; set; }

        public List<LegalRelation> LegalRelations { get; set; }
    }
}
