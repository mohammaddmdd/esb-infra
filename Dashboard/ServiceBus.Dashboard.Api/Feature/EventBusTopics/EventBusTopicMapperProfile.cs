using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands;
using ServiceBus.Dashboard.Feature.EventBusTopics.Models;


namespace ServiceBus.Dashboard.Feature.EventBusTopics
{
	public class EventBusTopicMapperProfile : Profile
	{
		public EventBusTopicMapperProfile()
		{
			CreateMap<CreateEventBusTopicCommand, EventBusTopic>()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
				;



			CreateMap<EventBusTopicDTO, EventBusTopic>()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
				.ReverseMap()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));

			CreateMap<EventBusTopicModuleApiDTO, EventBusTopicModuleApi>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
				.ForPath(dest => dest.ModuleApi.ApiName, opt => opt.MapFrom(src => src.ApiName))
				.ForPath(dest => dest.ModuleApi.Id, opt => opt.MapFrom(src => src.ApiId))
				.ForPath(dest => dest.ModuleApi.OperationId, opt => opt.MapFrom(src => src.OperationId))
				.ForPath(dest => dest.ModuleApi.Module.Name, opt => opt.MapFrom(src => src.ModuleName))
				.ForPath(dest => dest.WrapperMediator.Name, opt => opt.MapFrom(src => src.MediatorName))
				.ForPath(dest => dest.WrapperMediator.NameSpace, opt => opt.MapFrom(src => src.MediatorNameSpace))
				.ForPath(dest => dest.WrapperMediator.Id, opt => opt.MapFrom(src => src.MediatorId))
				.ForPath(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
				.ForPath(dest => dest.ProcessStrategy, opt => opt.MapFrom(src => src.ProcessStrategy))
				.ForPath(dest => dest.MaxConcurrentRequest, opt => opt.MapFrom(src => src.MaxConcurrentRequest))
				.ForPath(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
				.ForPath(dest => dest.MaxBatchTime, opt => opt.MapFrom(src => src.MaxBatchTime))
				.ForPath(dest => dest.MaxBatchCount, opt => opt.MapFrom(src => src.MaxBatchCount))
				.ForPath(dest => dest.GroupId, opt => opt.MapFrom(src => src.GroupId))
				.ReverseMap()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
				.ForMember(dest => dest.ApiId, opt => opt.MapFrom(src => src.ModuleApiId))
				.ForPath(dest => dest.ApiName, opt => opt.MapFrom(src => src.ModuleApi.ApiName))
				.ForPath(dest => dest.OperationId, opt => opt.MapFrom(src => src.ModuleApi.OperationId))
				.ForPath(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleApi.Module.Name))
				.ForPath(dest => dest.MediatorName, opt => opt.MapFrom(src => src.WrapperMediator.Name))
				.ForPath(dest => dest.MediatorNameSpace, opt => opt.MapFrom(src => src.WrapperMediator.NameSpace))
				.ForPath(dest => dest.MediatorId, opt => opt.MapFrom(src => src.WrapperMediator.Id))
				.ForPath(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
				.ForPath(dest => dest.ProcessStrategy, opt => opt.MapFrom(src => src.ProcessStrategy))
				.ForPath(dest => dest.MaxConcurrentRequest, opt => opt.MapFrom(src => src.MaxConcurrentRequest))
				.ForPath(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
				.ForPath(dest => dest.MaxBatchTime, opt => opt.MapFrom(src => src.MaxBatchTime))
				.ForPath(dest => dest.MaxBatchCount, opt => opt.MapFrom(src => src.MaxBatchCount))
				.ForPath(dest => dest.GroupId, opt => opt.MapFrom(src => src.GroupId))
				;

			CreateMap<UpdateEventBusTopicCommand, EventBusTopic>()
				.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
				;


			CreateMap<UpdateEventBusTopicModuleApiCommand, EventBusTopicModuleApi>()
				.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
				.ForMember(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
				.ForMember(dest => dest.ProcessStrategy, opt => opt.MapFrom(src => src.ProcessStrategy))
				.ForMember(dest => dest.MaxConcurrentRequest, opt => opt.MapFrom(src => src.MaxConcurrentRequest))
				.ForMember(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
				.ForMember(dest => dest.MaxBatchTime, opt => opt.MapFrom(src => src.MaxBatchTime))
				.ForMember(dest => dest.MaxBatchCount, opt => opt.MapFrom(src => src.MaxBatchCount))
				.ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.GroupId));



			CreateMap<CreateEventBusTopicModuleApiCommand, EventBusTopicModuleApiCreateModel>()
				.ForMember(dest => dest.EventBusTopicId, opt => opt.MapFrom(src => src.EventBusTopicId))
				.ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
				.ForMember(dest => dest.WrapperMediatorId, opt => opt.MapFrom(src => src.WrapperMediatorId))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
				.ForMember(dest => dest.AcknowledgementStrategy, opt => opt.MapFrom(src => src.AcknowledgementStrategy))
				.ForMember(dest => dest.ProcessStrategy, opt => opt.MapFrom(src => src.ProcessStrategy))
				.ForMember(dest => dest.MaxConcurrentRequest, opt => opt.MapFrom(src => src.MaxConcurrentRequest))
				.ForMember(dest => dest.IsBatch, opt => opt.MapFrom(src => src.IsBatch))
				.ForMember(dest => dest.MaxBatchTime, opt => opt.MapFrom(src => src.MaxBatchTime))
				.ForMember(dest => dest.MaxBatchCount, opt => opt.MapFrom(src => src.MaxBatchCount))
				.ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.GroupId))
				;


		}
	}
}