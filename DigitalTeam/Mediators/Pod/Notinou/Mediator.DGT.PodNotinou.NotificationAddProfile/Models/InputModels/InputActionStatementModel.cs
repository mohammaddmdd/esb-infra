using Newtonsoft.Json;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels
{
    public class InputActionStatement
    {
        public InputOperand Opearnd { get; set; }

        public string Operator{ get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Index{ get; set; }        
    }
}
