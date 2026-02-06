using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ViewModels;
using System.Net;
using System.Linq;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;


namespace Simulator.Shared.Models.EntityModels
{
    public class Module : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public List<ModuleApi> ModuleApis { get; set; }
        public Area Area { get; set; }
        public User User { get; set; }

        public static Module Set(ModuleModels.UpSert insertModel, long userId, int areaId)
        {
            return new Module()
            {
                Name = insertModel.Name,
                Description = insertModel.Description,
                State = insertModel.State,
                UserId = userId,
                AreaId = areaId
            };
        }

        public ModuleModels.Index ToIndex()
        {
            return new ModuleModels.Index()
            {
                Id = Id,
                //CreationDate = CreationDate,
                Name = Name,
                Description = Description,
                State = State,
                AreaId = AreaId,
                UserId = UserId
            };
        }

        public static Module SetNewESB(List<ModuleModels.Simulate> simulate, int areaId, long userId, string path)
        {
            var module = new Module()
            {
                Name = simulate.FirstOrDefault().ModuleSection,
                State = State.Active,
                AreaId = areaId,
                UserId = userId,
                ModuleApis = new List<ModuleApi>()
                {
                     new ModuleApi()
                     {
                          AreaId = areaId,
                          UserId = userId,
                          ContentType = "application/json",
                          ExecuteMode = ExecuteMode.Normal,
                          HttpMethod = (HttpMethod)Enum.Parse(typeof(HttpMethod), simulate.FirstOrDefault().MethodType),
                          Name = simulate.FirstOrDefault().ApiName,
                          Path = path,
                          SoapAction = simulate.FirstOrDefault().SoapAction,
                          FailedHttpStatusCode = HttpStatusCode.BadRequest,
                          SuccessHttpStatusCode = HttpStatusCode.OK,
                          TimeOut = 500,
                          State = State.Active,
                          Scenarios = new List<Scenario>(),
                          TemplateId = 1
                     }
                }
            };

            foreach (var s in simulate)
            {
                module.ModuleApis.FirstOrDefault().Scenarios.Add(new Scenario()
                {
                    AreaId = areaId,
                    UserId = userId,
                    ContentType = "application/json",
                    HttpStatusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), s.HttpStatusCode.ToString()),
                    Name = s.IsSuccessStatusCode ? "Success" : "Failed",
                    ResponseBody = s.ResponseBody,
                    State = State.Active,
                    Conditions = new List<Condition>()
                                   {
                                       new Condition()
                                       {
                                            AreaId = areaId,
                                            UserId = userId,
                                            IgnoreCase = true,
                                            IsInclusive = true,
                                            KeyCell = KeyCell.Body,
                                            KeyValue = s.RequestBody,
                                            State = State.Active
                                       }
                                   }
                });
            }

            return module;
        }

        public static Module SetNewThirdParty(List<ModuleModels.Simulate> simulate, int areaId, long userId, string path)
        {
            var module = new Module()
            {
                Name = path,
                State = State.Active,
                AreaId = areaId,
                UserId = userId,
                ModuleApis = new List<ModuleApi>()
                {
                     new ModuleApi()
                     {
                          AreaId = areaId,
                          UserId = userId,
                          ContentType = "application/json",
                          ExecuteMode = ExecuteMode.Normal,
                          HttpMethod = HttpMethod.POST,
                          Name = path,
                          Path = new Uri(path).LocalPath.Trim('/'),
                          FailedHttpStatusCode = HttpStatusCode.BadRequest,
                          SuccessHttpStatusCode = HttpStatusCode.OK,
                          TimeOut = 500,
                          State = State.Active,
                          Scenarios = new List<Scenario>(),
                          TemplateId = 1
                     }
                }
            };

            foreach (var s in simulate)
            {
                module.ModuleApis.FirstOrDefault().Scenarios.Add(new Scenario()
                {
                    AreaId = areaId,
                    UserId = userId,
                    ContentType = "application/json",
                    HttpStatusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), s.HttpStatusCode.ToString()),
                    Name = s.HttpStatusCode == 200 ? "Success" : "Failed",
                    ResponseBody = s.ResponseBody,
                    State = State.Active,
                    Conditions = new List<Condition>()
                                   {
                                       new Condition()
                                       {
                                            AreaId = areaId,
                                            UserId = userId,
                                            IgnoreCase = true,
                                            IsInclusive = true,
                                            KeyCell = KeyCell.Body,
                                            KeyValue = s.RequestBody,
                                            State = State.Active
                                       }
                                   }
                });
            }

            return module;
        }

        public static Module SetUpdateESB(List<ModuleModels.Simulate> simulate, Module module, int areaId, long userId, string path)
        {
            module.ModuleApis.Add(new ModuleApi()
            {
                AreaId = areaId,
                UserId = userId,
                ContentType = "application/json",
                ExecuteMode = ExecuteMode.Normal,
                HttpMethod = (HttpMethod)Enum.Parse(typeof(HttpMethod), simulate.FirstOrDefault().MethodType),
                Name = simulate.FirstOrDefault().ApiName,
                Path = path,
                SoapAction = simulate.FirstOrDefault().SoapAction,
                FailedHttpStatusCode = HttpStatusCode.BadRequest,
                SuccessHttpStatusCode = HttpStatusCode.OK,
                TimeOut = 500,
                State = State.Active,
                Scenarios = new List<Scenario>(),
                ModuleId = module.Id,
                TemplateId = 1
            });

            foreach (var s in simulate)
            {
                module.ModuleApis.LastOrDefault().Scenarios.Add(new Scenario()
                {
                    AreaId = areaId,
                    UserId = userId,
                    ContentType = "application/json",
                    HttpStatusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), s.HttpStatusCode.ToString()),
                    Name = s.IsSuccessStatusCode ? "Success" : "Failed",
                    ResponseBody = s.ResponseBody,
                    State = State.Active,
                    Conditions = new List<Condition>()
                                   {
                                       new Condition()
                                       {
                                            AreaId = areaId,
                                            UserId = userId,
                                            IgnoreCase = true,
                                            IsInclusive = true,
                                            KeyCell = KeyCell.Body,
                                            KeyValue = s.RequestBody,
                                            State = State.Active
                                       }
                                   }
                });
            }

            return module;
        }

        public static Module SetUpdateThirdParty(List<ModuleModels.Simulate> simulate, Module module, int areaId, long userId, string path)
        {
            module.ModuleApis.Add(new ModuleApi()
            {
                AreaId = areaId,
                UserId = userId,
                ContentType = "application/json",
                ExecuteMode = ExecuteMode.Normal,
                HttpMethod = HttpMethod.POST,
                Name = path,
                Path = new Uri(path).LocalPath.Trim('/'),
                FailedHttpStatusCode = HttpStatusCode.BadRequest,
                SuccessHttpStatusCode = HttpStatusCode.OK,
                TimeOut = 500,
                State = State.Active,
                Scenarios = new List<Scenario>(),
                ModuleId = module.Id,
                TemplateId = 1

            });

            foreach (var s in simulate)
            {
                module.ModuleApis.LastOrDefault().Scenarios.Add(new Scenario()
                {
                    AreaId = areaId,
                    UserId = userId,
                    ContentType = "application/json",
                    HttpStatusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), s.HttpStatusCode.ToString()),
                    Name = s.HttpStatusCode == 200 ? "Success" : "Failed",
                    ResponseBody = s.ResponseBody,
                    State = State.Active,
                    Conditions = new List<Condition>()
                                   {
                                       new Condition()
                                       {
                                            AreaId = areaId,
                                            UserId = userId,
                                            IgnoreCase = true,
                                            IsInclusive = true,
                                            KeyCell = KeyCell.Body,
                                            KeyValue = s.RequestBody,
                                            State = State.Active
                                       }
                                   }
                });
            }

            return module;
        }
    }

    public class ModuleWithUserRole : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public Role UserRole { get; set; }
        public virtual List<ModuleApi> ModuleApis { get; set; }
        public virtual Area Area { get; set; }
        public virtual User User { get; set; }


        public static ModuleWithUserRole Create(Module module)
        {
            return new ModuleWithUserRole()
            {
                Id = module.Id,
                Name = module.Name,
                Description = module.Description,
                State = module.State,
                UserId = module.UserId,
                AreaId = module.AreaId,
                UserRole = module.User.Role
            };
        }

        public ModuleWithRoleModels.Index ToIndex()
        {
            return new ModuleWithRoleModels.Index()
            {
                Id = Id,
                Name = Name,
                Description = Description,
                State = State,
                AreaId = AreaId,
                UserId = UserId,
                Role = UserRole
            };
        }
    }
}