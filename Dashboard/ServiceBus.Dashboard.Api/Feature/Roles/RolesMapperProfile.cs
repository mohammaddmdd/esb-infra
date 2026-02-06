using AutoMapper;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models;
using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.Roles
{
    public class RolesMapperProfile : Profile
    {
        public RolesMapperProfile()
        {
            CreateMap<Role, RoleDTO>();
        }
    }
}
