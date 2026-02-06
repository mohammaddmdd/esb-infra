
namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class ActivationMethodResponse
    {
        public string Type { get; set; }

        public string Value { get; set; }
    }

    public class ActivationMethodResult
    {
        public string Type { get; set; }

        public string Value { get; set; }

        public static ActivationMethodResult Create(ActivationMethodResponse response)
        {
            if (response is null)
                return null;
            return new ActivationMethodResult
            {
                Type = response.Type,
                Value = response.Value
            };
        }
    }
}
