using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.Dashboard.Api.Helpers
{
	public static class EntityAuditHelper
	{
		public static void SetCreateData<TEntity>(this TEntity entity, int userId = 0) where TEntity : IEntity
		{
			entity.CreatedAt = DateTime.Now;
			entity.CreatedBy = userId;
			entity.Version = 1;
		}

		public static void SetUpdateData<TEntity>(this TEntity entity, int userId = 0) where TEntity : IEntity
		{
			entity.UpdatedAt = DateTime.Now;
			entity.UpdatedBy = userId;
			entity.Version++;
		}
	}
}
