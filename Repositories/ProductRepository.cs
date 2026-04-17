using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class ProductRepository : RepositoryBase
    {
        public List<Product> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Product
                    .AsNoTracking()
                    .Include(x => x.ProductCategory)
                    .Include(x => x.MeasurementUnit)
                    .Include(x => x.ProductStatus)
                    .OrderBy(x => x.Name)
                    .ToList();
            }
        }

        public int Save(Product source)
        {
            using (var context = CreateContext())
            {
                Product target;

                if (source.ProductId == 0)
                {
                    target = new Product();
                    context.Product.Add(target);
                }
                else
                {
                    target = context.Product.First(x => x.ProductId == source.ProductId);
                }

                target.Article = source.Article;
                target.Name = source.Name;
                target.ProductCategoryId = source.ProductCategoryId;
                target.Description = source.Description;
                target.MeasurementUnitId = source.MeasurementUnitId;
                target.ProductStatusId = source.ProductStatusId;
                target.StandardPrice = source.StandardPrice;
                target.LeadTimeDays = source.LeadTimeDays;
                target.CreatedAt = source.CreatedAt == default(System.DateTime)
                    ? System.DateTime.Now
                    : source.CreatedAt;

                context.SaveChanges();
                return target.ProductId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Product.FirstOrDefault(x => x.ProductId == id);
                if (entity != null)
                {
                    context.Product.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
