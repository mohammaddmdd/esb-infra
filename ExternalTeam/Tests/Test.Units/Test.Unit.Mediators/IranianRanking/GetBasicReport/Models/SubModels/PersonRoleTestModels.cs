namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels
{
    public class PersonRoleResponseTest
    {
        public string Title { get; set; }
        public long? NumberOfContracts { get; set; }
    }
    public class PersonRoleResultTest
    {
        public string Title { get; set; }
        public long? NumberOfContracts { get; set; }

        internal static PersonRoleResultTest Create(PersonRoleResponseTest personRole)
        {
            if (personRole == null) return null;
            return new PersonRoleResultTest
            {
                Title = personRole.Title,
                NumberOfContracts = personRole.NumberOfContracts
            };
        }
    }
}
