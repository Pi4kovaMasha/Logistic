namespace Logistic.Repositories
{
    public abstract class RepositoryBase
    {
        protected IntegratedProductionLogisticsDBEntities CreateContext()
        {
            return DbContextFactory.Create();
        }
    }
}
