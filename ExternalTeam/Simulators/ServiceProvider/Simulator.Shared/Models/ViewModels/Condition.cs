using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Simulator.Shared.Enums;
using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;

namespace Simulator.Shared.Models.ViewModels
{
    public class ConditionModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(5000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long Key { get; set; }
            public long Parent { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(Operator), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public Operator? Operator { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(KeyCell), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public KeyCell? KeyCell { get; set; }
            public string KeyValue { get; set; }
            public bool? IgnoreCase { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long ScenarioId { get; set; }
            public long? ParentId { get; set; }
            public bool? IsInclusive { get; set; }
            public long UserId { get; set; }
            public int? AreaId { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State? State { get; set; }
        }

        public class DTO : Base
        {
            public TemplateKind? EncryptionKind { get; set; }
            public UpSert ToUpsert()
            {
                return new UpSert()
                {
                    Id = Id,
                    Key = Key,
                    IgnoreCase = IgnoreCase,
                    KeyCell = KeyCell,
                    KeyValue = KeyValue,
                    Description = Description,
                    Operator = Operator,
                    Parent = Parent,
                    ScenarioId = ScenarioId,
                    ParentId = ParentId,
                    IsInclusive = IsInclusive,
                    AreaId = AreaId,
                    UserId = UserId,
                };
            }
        }

        public class Index : Base
        {

        }

        public class UpSert : Base
        {
            public List<UpSert> Conditions { get; set; }
            public UpSert Condition { get; set; }

            public bool IsValid()
            {
                if (Condition != null && Condition.Operator == null)
                    return false;

                if (Operator != null)
                {
                    if (KeyCell != null || KeyValue != null || IgnoreCase != null || (Id == 0 && (Conditions == null || Conditions.Count < 2)))
                        return false;
                }
                else
                {
                    if (KeyCell == null || KeyValue == null || IgnoreCase == null)
                        return false;
                }
                if (Conditions != null)
                {
                    var flag = true;
                    foreach (var c in Conditions)
                        flag &= c.IsValid();
                    return flag;
                }

                return true;
            }

            #region Comments

            //public UpSert FindById(int id)
            //{
            //    if (Id == id)
            //        return this;
            //    if (Conditions != null)
            //        foreach (var cd in Conditions)
            //        {
            //            var result = cd.FindById(id);
            //            if (result == null)
            //                continue;
            //            return result;
            //        }
            //    return null;
            //}

            //public List<int> FindIdsInCondition(List<int> ids)
            //{
            //    if (Id != 0)
            //        ids.Add(Id);
            //    if (Conditions != null)
            //        foreach (var cd in Conditions)
            //            cd.FindIdsInCondition(ids);

            //    return ids.Distinct().ToList();
            //}

            //public Db RemoveConditionWithIds()
            //{
            //    if (Conditions != null)
            //        foreach (var condition in Conditions.ToArray())
            //        {
            //            if (condition.Id != 0)
            //            {
            //                Conditions.Remove(condition);
            //            }
            //            else
            //                condition.RemoveConditionWithIds();
            //        }

            //    return this;
            //}

            //public UpSert SetUpsertWithId(UpSert upSert)
            //{
            //    if (upSert.Id == 0 && upSert.UID == UID)
            //        upSert.Id = Id;
            //    if (upSert.Conditions != null && Conditions != null)
            //    {
            //        foreach (var ucnd in upSert.Conditions)
            //            foreach (var dcnd in Conditions)
            //                dcnd.SetUpsertWithId(ucnd);
            //    }
            //    return upSert;
            //}

            //public class Db : Base
            //{
            //    public virtual ScenarioModels.Db ConditionScenario { get; set; }
            //    public virtual List<Db> Conditions { get; set; }
            //    public virtual Db Condition { get; set; }
            //    //[NotMapped]
            //    //public string UID { get; set; }

            //    public static Db Set(UpSert upsertModel)
            //    {
            //        if (upsertModel == null)
            //            return null;

            //        return new Db()
            //        {
            //            Id = upsertModel.Id,
            //            Name = upsertModel.Name,
            //            IgnoreCase = upsertModel.IgnoreCase,
            //            KeyCell = upsertModel.KeyCell,
            //            KeyValue = upsertModel.KeyValue,
            //            Operator = upsertModel.Operator,
            //            ParentId = upsertModel.Condition != null && upsertModel.Condition.Id != 0 ? upsertModel.Condition.Id : upsertModel.ParentId,
            //            ScenarioId = upsertModel.ScenarioId,
            //            Conditions = upsertModel.Conditions?.Select(uc => Set(uc)).ToList(),
            //            //UID = upsertModel.UID
            //        };
            //    }

            //    public static Db Set(Db db)
            //    {
            //        return new Db()
            //        {
            //            Id = db.Id,
            //            Name = db.Name,
            //            IgnoreCase = db.IgnoreCase,
            //            KeyCell = db.KeyCell,
            //            KeyValue = db.KeyValue,
            //            Operator = db.Operator,
            //            ParentId = db.ParentId,
            //            ScenarioId = db.ScenarioId,
            //            Conditions = db.Conditions?.Select(uc => Set(uc)).ToList(),
            //            Condition = db.Condition
            //        };
            //    }
            //}

            //public static Index Set(Db dbModel)
            //{
            //    return new Index()
            //    {
            //        Id = dbModel.Id,
            //        Key = dbModel.Id,
            //        Parent = dbModel.ParentId ?? 0,
            //        CreationDate = dbModel.CreationDate,
            //        Name = dbModel.Name,
            //        IgnoreCase = dbModel.IgnoreCase,
            //        KeyCell = dbModel.KeyCell,
            //        KeyValue = dbModel.KeyValue,
            //        Operator = dbModel.Operator,
            //        ParentId = dbModel.ParentId,
            //        ScenarioId = dbModel.ScenarioId
            //    };
            //}

            #endregion
        }
    }
    public class ConditionWithRoleModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(5000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long Key { get; set; }
            public long Parent { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(Operator), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public Operator? Operator { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(KeyCell), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public KeyCell? KeyCell { get; set; }
            public string KeyValue { get; set; }
            public bool? IgnoreCase { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long ScenarioId { get; set; }
            public long? ParentId { get; set; }
            public bool? IsInclusive { get; set; }
            public long UserId { get; set; }
            public int AreaId { get; set; }
            public Role Role { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State? State { get; set; }
        }
        public class Index : Base { }
    }
}