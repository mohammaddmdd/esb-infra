using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Simulator.Shared.Models;
using Newtonsoft.Json;
using System.Linq;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.CacheModels;

namespace Simulator.Shared.Models.EntityModels
{
    public class Scenario : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public string ResponseBody { get; set; }
        public string ContentType { get; set; }
        public State State { get; set; }
        public long ModuleApiId { get; set; }
        public string ResponseHeader { get; set; }
        public ModuleApi ScenarioModuleApi { get; set; }
        public List<Condition> Conditions { get; set; }
        public Area Area { get; set; }
        public User User { get; set; }
        public string Postman { get; set; }

        public static Scenario Set(ScenarioModels.UpSert insertModel, long userId)
        {
            return new Scenario()
            {
                Name = insertModel.Name,
                Description = insertModel.Description,
                ModuleApiId = insertModel.ApiId,
                ContentType = insertModel.ContentType,
                HttpStatusCode = insertModel.HttpStatusCode,
                ResponseHeader = insertModel.ResponseHeader,
                ResponseBody = insertModel.ResponseBody,
                State = insertModel.State,
                UserId = userId,
                AreaId = insertModel.AreaId
            };
        }

        public ScenarioModels.Index ToIndex()
        {
            return new ScenarioModels.Index()
            {
                Id = Id,
                Name = Name,
                Description = Description,
                ApiId = ModuleApiId,
                ContentType = ContentType,
                HttpStatusCode = HttpStatusCode,
                ResponseHeader = ResponseHeader,
                ResponseBody = ResponseBody,
                State = State,
                Postman = Postman,
                AreaId = AreaId,
                UserId = UserId,
                UserRoleId = User != null ? ((int)User.Role).ToString() : string.Empty,
                ModuleApiName = ScenarioModuleApi?.Name
            };
        }

        public ScenarioModels.AggregateCondition ToAggregateCondition()
        {
            return new ScenarioModels.AggregateCondition()
            {
                Body = string.Join(',', Conditions.Where(c => c.KeyCell == KeyCell.Body).Select(c => c.KeyValue)),
                Header = string.Join(',', Conditions.Where(c => c.KeyCell == KeyCell.Header).Select(c => c.KeyValue)),
                QueryString = string.Join(',', Conditions.Where(c => c.KeyCell == KeyCell.QueryString).Select(c => c.KeyValue))
            };
        }

        public CacheScenario ToCache()
        {
            return new CacheScenario()
            {
                Conditions = Conditions.Where(c => c.ParentId == null).Select(c => c.ToCache()).ToList(),
                ContentType = ContentType,
                Description = Description,
                HttpStatusCode = HttpStatusCode,
                ModuleApiId = ModuleApiId,
                Name = Name,
                ResponseBody = ResponseBody,
                ResponseHeader = ResponseHeader,
                State = State
            };
        }
    }
    public class ScenarioWithRole : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public string ResponseBody { get; set; }
        public string ContentType { get; set; }
        public State State { get; set; }
        public long ModuleApiId { get; set; }
        public string ResponseHeader { get; set; }
        public virtual ModuleApi ScenarioModuleApi { get; set; }
        public virtual List<Condition> Conditions { get; set; }
        public virtual Area Area { get; set; }
        public virtual User User { get; set; }
        public string Postman { get; set; }
        public Role UserRole { get; set; }
        public string ModuleApiName { get; set; }

        public static ScenarioWithRole Create(Scenario scenario)
        {
            return new ScenarioWithRole()
            {
                Id = scenario.Id,
                Name = scenario.Name,
                Description = scenario.Description,
                ModuleApiId = scenario.ModuleApiId,
                ContentType = scenario.ContentType,
                HttpStatusCode = scenario.HttpStatusCode,
                ResponseHeader = scenario.ResponseHeader,
                ResponseBody = scenario.ResponseBody,
                State = scenario.State,
                UserId = scenario.UserId,
                AreaId = scenario.AreaId,
                UserRole = scenario.User.Role,
                ModuleApiName = scenario?.ScenarioModuleApi?.Name
            };
        }

        public new ScenarioWithRoleModels.Index ToIndex()
        {
            return new ScenarioWithRoleModels.Index()
            {
                Id = Id,
                Name = Name,
                Description = Description,
                ApiId = ModuleApiId,
                ContentType = ContentType,
                HttpStatusCode = HttpStatusCode,
                ResponseHeader = ResponseHeader,
                ResponseBody = ResponseBody,
                State = State,
                Postman = Postman,
                ModuleApiName = ModuleApiName,
                AreaId = AreaId,
                UserId = UserId,
                Role = UserRole,
            };
        }
    }
}