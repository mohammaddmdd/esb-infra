using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Simulator.Shared.Models.EntityModels
{
    public class Condition : ObjectModel
    {
        public string Description { get; set; }
        public Operator? Operator { get; set; }
        public KeyCell? KeyCell { get; set; }
        public string KeyValue { get; set; }
        public bool? IgnoreCase { get; set; }
        public long ScenarioId { get; set; }
        public long? ParentId { get; set; }
        public Scenario ConditionScenario { get; set; }
        public List<Condition> Conditions { get; set; }
        public Condition ParentCondition { get; set; }
        public bool? IsInclusive { get; set; }
        public Area Area { get; set; }
        public User User { get; set; }
        public State? State { get; set; }
        public string PlainText { get; set; }

        public static Condition Set(ConditionModels.UpSert upsertModel, long userId, int areaId)
        {
            if (upsertModel == null)
                return null;

            return new Condition()
            {
                Id = upsertModel.Id,
                Description = upsertModel.Description,
                IgnoreCase = upsertModel.IgnoreCase,
                KeyCell = upsertModel.KeyCell,
                KeyValue = upsertModel.KeyValue,
                Operator = upsertModel.Operator,
                ParentId = upsertModel.Condition != null && upsertModel.Condition.Id != 0 ? upsertModel.Condition.Id : upsertModel.ParentId,
                ScenarioId = upsertModel.ScenarioId,
                Conditions = upsertModel.Conditions?.Select(uc => Set(uc, userId, areaId)).ToList(),
                IsInclusive = upsertModel.IsInclusive,
                UserId = userId,
                AreaId = areaId,
                State = upsertModel.State
            };
        }


        public ConditionModels.Index ToIndex()
        {
            return new ConditionModels.Index()
            {
                Id = Id,
                Key = Id,
                Parent = ParentId ?? 0,
                //CreationDate = CreationDate,
                Description = Description,
                IgnoreCase = IgnoreCase,
                KeyCell = KeyCell,
                KeyValue = KeyValue,
                Operator = Operator,
                ParentId = ParentId,
                ScenarioId = ScenarioId,
                IsInclusive = IsInclusive,
                State = State
            };
        }

        public CacheCondition ToCache()
        {
            return new CacheCondition()
            {
                Conditions = Conditions,
                Description = Description,
                IgnoreCase = IgnoreCase,
                IsInclusive = IsInclusive,
                KeyCell = KeyCell,
                KeyValue = KeyValue,
                Operator = Operator,
                ParentId = ParentId,
                ScenarioId = ScenarioId,
                ScenarioContentType = ConditionScenario.ContentType,
                ScenarioDescription = ConditionScenario.Description,
                ScenarioHttpStatusCode = ConditionScenario.HttpStatusCode,
                ScenarioName = ConditionScenario.Name,
                ScenarioResponseBody = ConditionScenario.ResponseBody,
                ScenarioResponseHeader = ConditionScenario.ResponseHeader,
                ScenarioState = ConditionScenario.State
            };
        }
    }
    public class ConditionWithRole : ObjectModel
    {
        public string Description { get; set; }
        public Operator? Operator { get; set; }
        public KeyCell? KeyCell { get; set; }
        public string KeyValue { get; set; }
        public bool? IgnoreCase { get; set; }
        public long ScenarioId { get; set; }
        public long? ParentId { get; set; }
        public virtual Scenario ConditionScenario { get; set; }
        public virtual List<Condition> Conditions { get; set; }
        public virtual Condition ParentCondition { get; set; }
        public bool? IsInclusive { get; set; }
        public virtual Area Area { get; set; }
        public virtual User User { get; set; }
        public Role UserRole { get; set; }
        public State? State { get; set; }


        public static ConditionWithRole Create(Condition condition)
        {
            return new ConditionWithRole()
            {
                Id = condition.Id,
                Description = condition.Description,
                IgnoreCase = condition.IgnoreCase,
                KeyCell = condition.KeyCell,
                KeyValue = condition.KeyValue,
                Operator = condition.Operator,
                ParentId = condition.ParentId,
                ScenarioId = condition.ScenarioId,
                Conditions = condition.Conditions,
                IsInclusive = condition.IsInclusive,
                UserId = condition.UserId,
                AreaId = condition.AreaId,
                UserRole = condition.User.Role,
                State = condition.State
            };
        }
        public ConditionWithRoleModels.Index ToIndex()
        {
            return new ConditionWithRoleModels.Index()
            {
                Id = Id,
                Key = Id,
                Parent = ParentId ?? 0,
                Description = Description,
                IgnoreCase = IgnoreCase,
                KeyCell = KeyCell,
                KeyValue = KeyValue,
                Operator = Operator,
                ParentId = ParentId,
                ScenarioId = ScenarioId,
                IsInclusive = IsInclusive,
                AreaId = AreaId,
                UserId = UserId,
                Role = UserRole,
                State = State
            };
        }
    }
}