using Simulator.Shared.Enums;
using Simulator.Shared.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Simulator.Shared.Models.EntityModels
{
    public class User
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string MobileNumber { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
        public Role Role { get; set; }
        public List<Module> Modules { get; set; }
        public List<ModuleApi> ModuleApis { get; set; }
        public List<Scenario> Scenarios { get; set; }
        public List<Condition> Conditions { get; set; }
        public int AreaId { get; set; }
        public Area Area { get; set; }

        public static User Set(UserModels.UpSert insertModel)
        {
            return new User()
            {
                FirstName = insertModel.FirstName,
                LastName = insertModel.LastName,
                Role = insertModel.Role,
                UserName = insertModel.UserName,
                Password = insertModel.Password,
                MobileNumber = insertModel.MobileNumber,
                Description = insertModel.Description,
                State = insertModel.State
            };
        }

        public UserModels.Index ToIndex()
        {
            return new UserModels.Index()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                MobileNumber = MobileNumber,
                Password = Password,
                Role = Role,
                UserName = UserName,
                Description = Description,
                State = State
            };
        }
        public UserModels.VmIndex ToViewModel()
        {
            return new UserModels.VmIndex()
            {

                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                MobileNumber = MobileNumber,
                Password = Password,
                Role = Role,
                UserName = UserName,
                Description = Description,
                State = State,
                AreaName = Area.Name,
                AreaId = AreaId

            };
        }

        public UserModels.SingleBase ToSingleModel()
        {
            return new UserModels.SingleBase()
            {
                Id = Id,
                FirstName = FirstName,
                LastName = LastName,
                MobileNumber = MobileNumber,
                UserName = UserName,
                Description = Description,
                AreaId = AreaId,
                Password = Password,
                Role = Role,
                State = State
            };
        }

    }
}
