namespace Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels
{
    public class PersonRoleResponse
    {
        public string Title { get; set; }

        public long? NumberOfContracts { get; set; }
    }

    public class PersonRoleResult
    {
        public string Title { get; set; }

        public long? NumberOfContracts { get; set; }

        public static PersonRoleResult Create(PersonRoleResponse personRole)
        {
            if (personRole == null) return null;
            return new PersonRoleResult
            {
                Title = personRole.Title,
                NumberOfContracts = personRole.NumberOfContracts
            };
        }
    }
}
