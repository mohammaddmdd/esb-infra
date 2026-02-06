using Newtonsoft.Json;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.TemplateModels;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class EncryptionData
    {
        //public TemplateKind? TemplateKind { get; set; }
        public string TemplateKind { get; set; }
        public HarimTemplate HarimTemplate { get; set; }
        public ManaTemplate ManaTemplate { get; set; }        
        public string PrivateKeyPem { get; set; }

        public static EncryptionData Set(ModuleApi moduleApi)
        {
            if (moduleApi?.Template?.Content == null)
                return null;

            return new EncryptionData()
            {
                TemplateKind = moduleApi.Template.Kind,
                PrivateKeyPem = moduleApi.PrivateKeyPem,
                HarimTemplate = moduleApi.Template.Kind != "Mana" ? JsonConvert.DeserializeObject<HarimTemplate>(moduleApi.Template.Content) : null,
                ManaTemplate = moduleApi.Template.Kind == "Mana" ? JsonConvert.DeserializeObject<ManaTemplate>(moduleApi.Template.Content) : null,
            };
        }
    }
}
