using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Model;
using ServiceBus.Dashboard.Feature.Clients.Models;

namespace ServiceBus.Dashboard.Api.Feature.Clients
{
    public class ClientsMapperProfile : Profile
    {
        public ClientsMapperProfile()
        {

            CreateMap<ClientDTO, Client>()
                .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKey.Trim(' ')))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.PublicKey, opt => opt.MapFrom(src => src.PublicKey))
                .ForMember(dest => dest.CryptographyResponsePublicKey, opt => opt.MapFrom(src => src.CryptographyResponsePublicKey))
                .ForMember(dest => dest.CIFAuthNickname, opt => opt.MapFrom(src => src.Nickname))
                .ForMember(dest => dest.CIFAuthPassword, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber.Trim(' ')))
                .ReverseMap()
                .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKey.Trim(' ')))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.Enabled))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.CryptographyResponsePublicKey, opt => opt.MapFrom(src => src.CryptographyResponsePublicKey))
                .ForMember(dest => dest.RegisterDate, opt => opt.MapFrom(src => src.RegisterDate))
                .ForMember(dest => dest.PublicKey, opt => opt.MapFrom(src => src.PublicKey))
                .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.CIFAuthNickname))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.CIFAuthPassword))
                .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber.Trim(' ')))
                .ForMember(dest => dest.CIFStaticPassword, opt => opt.MapFrom(src => src.CIFStaticPassword));

            CreateMap<UpdateClientCommand, ClientUpdateModel>()
                .ForMember(dest => dest.ApiKey, opt => opt.MapFrom(src => src.ApiKey.Trim(' ')))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.PublicKey, opt => opt.MapFrom(src => src.PublicKey))
                .ForMember(dest => dest.CryptographyResponsePublicKey, opt => opt.MapFrom(src => src.CryptographyResponsePublicKey))
                .ForMember(dest => dest.Nickname, opt => opt.MapFrom(src => src.Nickname.Trim(' ')))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password));

            CreateMap<ClientIpCommand, ClientIpModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.IpAddress.Trim(' ')))
                .ForMember(dest => dest.ActiveFrom, opt => opt.MapFrom(src => src.ActiveFrom))
                .ForMember(dest => dest.ActiveUntil, opt => opt.MapFrom(src => src.ActiveUntil));

            CreateMap<ClientIp,ClientIpDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.IpAddress))
                .ForMember(dest => dest.ActiveFrom, opt => opt.MapFrom(src => src.ActiveFrom))
                .ForMember(dest => dest.ActiveUntil, opt => opt.MapFrom(src => src.ActiveUntil));

            CreateMap<ClientIpDTO, ClientIpModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.IpAddress, opt => opt.MapFrom(src => src.IpAddress))
                .ForMember(dest => dest.ActiveFrom, opt => opt.MapFrom(src => src.ActiveFrom))
                .ForMember(dest => dest.ActiveUntil, opt => opt.MapFrom(src => src.ActiveUntil));

            CreateMap<ClientIpAddCommand, AddRangeClientIpModel>()
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.IpInfo, opt => opt.MapFrom(src => src.IpInfo));

            CreateMap<ClientAccountCommand, ClientAccountModel>()
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.AccountNo, opt => opt.MapFrom(src => src.AccountNo.Trim(' ')));

            CreateMap<ClientAccount, ClientAccountDto>()
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.AccountNo, opt => opt.MapFrom(src => src.AccountNo));
        }
    }
}
