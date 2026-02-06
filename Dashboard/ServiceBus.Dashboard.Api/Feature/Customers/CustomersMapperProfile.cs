using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;
using ServiceBus.Dashboard.Feature.Customers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace ServiceBus.Dashboard.Feature.Customers
{
    public class CustomersMapperProfile : Profile
    {
        public CustomersMapperProfile()
        {
            CreateMap<CreateCustomerCommand, Customer>()
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')));


            CreateMap<CustomerDTO, Customer>()
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ReverseMap()
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.Enabled))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));


            CreateMap<UpdateCustomerCommand, Customer>()
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')));

            CreateMap<UpdateCustomerClientCommand, ClientUpdateModel>()
              .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKey.Trim(' ')))
              .ForMember(dest => dest.CryptographyResponsePublicKey, opt => opt.MapFrom(src => src.CryptographyResponsePublicKey))
              .ForMember(dest => dest.EntityStatus, opt => opt.MapFrom(src => src.EntityStatus))
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
              .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
              .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
              .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Nickname.Trim(' ')))
              .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
              .ForMember(dest => dest.PublicKey, opt => opt.MapFrom(src => src.PublicKey))
              .ForMember(dest => dest.ValidAccounts, opt => opt.MapFrom(src => src.ValidAccounts))
              .ForMember(dest => dest.OrganizationCode, opt => opt.MapFrom(src => src.OrganizationCode))
              .ForMember(dest => dest.SSOClientId, opt => opt.MapFrom(src => src.SSOClientId))
              .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber.Trim(' ')))
              .ForMember(dest => dest.CIFStaticPassword, opt => opt.MapFrom(src => src.CIFStaticPassword));

            CreateMap<ClientUpdateModel, UpdateCustomerClientCommand>()
             .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKey.Trim(' ')))
             .ForMember(dest => dest.CryptographyResponsePublicKey, opt => opt.MapFrom(src => src.CryptographyResponsePublicKey))
             .ForMember(dest => dest.EntityStatus, opt => opt.MapFrom(src => src.EntityStatus))
             .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
             .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
             .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
             .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Nickname.Trim(' ')))
             .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
             .ForMember(dest => dest.PublicKey, opt => opt.MapFrom(src => src.PublicKey))
             .ForMember(dest => dest.ValidAccounts, opt => opt.MapFrom(src => src.ValidAccounts))
             .ForMember(dest => dest.OrganizationCode, opt => opt.MapFrom(src => src.OrganizationCode))
             .ForMember(dest => dest.CIFStaticPassword, opt => opt.MapFrom(src => src.CIFStaticPassword));
        }
    }
}