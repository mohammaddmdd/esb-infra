using Simulator.Shared.Models.ViewModels;
using System.Collections.Generic;

namespace Simulator.Shared.Models.EntityModels
{
    public class Area
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ApiKey> ApiKeys { get; set; }
        public List<User> Users { get; set; }
        public List<Module> Modules { get; set; }
        public List<ModuleApi> ModuleApis { get; set; }
        public List<Scenario> Scenarios { get; set; }
        public List<Condition> Conditions { get; set; }
        public static Module Set(AreaModels.UpSert insertModel, long userId, int areaId)
        {
            return new Module()
            {
                Name = insertModel.Name
            };
        }

        public AreaModels.Index ToIndex()
        {
            return new AreaModels.Index()
            {
                Id = Id,
                Name = Name
            };
        }
    }
}
