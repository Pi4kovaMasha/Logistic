namespace Logistic.Repositories
{
    public static class DbContextFactory
    {
        public static IntegratedProductionLogisticsDBEntities Create()
        {
            // Если EDMX сгенерировал другое имя контекста, замените его здесь вручную.
            return new IntegratedProductionLogisticsDBEntities();
        }
    }
}
