namespace Models.Mapping
{
    public class BaseMapper<TEntity, TResource>
    {
        public virtual TEntity MapToEntity(TResource resource)
        {
            throw new NotImplementedException();
        }

        public virtual TResource MapToResource(TEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
