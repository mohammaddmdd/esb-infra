namespace Mediator.BusinessRule.WebService
{
    public class AssemblyBasicInfoModel
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Type { get; set; }
        public int? ParentId { get; set; }
        public string ParentName { get; set; }
        public string TypeName { get; set; }
    }
}
