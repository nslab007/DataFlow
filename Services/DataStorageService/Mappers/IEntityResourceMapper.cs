using DataStorageService.Entities.Vantage;
namespace DataStorageService.Mappers
{
    public interface IMapper { }

    public interface IEntityResourceMapper<TEntity, TResource> : IMapper
    {
        TEntity MapToEntity(TResource resource);
        TResource MapToResource(TEntity entity);
    }
}