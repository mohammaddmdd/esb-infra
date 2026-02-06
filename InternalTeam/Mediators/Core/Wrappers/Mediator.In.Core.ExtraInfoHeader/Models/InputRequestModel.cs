namespace Mediator.In.Core.ExtraInfoHeader.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public List<Detail> SystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
