namespace Models.Mapping
{
    public interface IEntityResourceMapper<TEntity, TResource> : IMapper
    {
        TEntity MapToEntity(TResource resource);
        TResource MapToResource(TEntity entity);
    }
}
