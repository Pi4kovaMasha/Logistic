using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class MaterialRepository : RepositoryBase
    {
        public List<Material> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Material
                    .AsNoTracking()
                    .Include(x => x.MaterialType)
                    .Include(x => x.MeasurementUnit)
                    .OrderBy(x => x.Name)
                    .ToList();
            }
        }

        public int Save(Material source)
        {
            using (var context = CreateContext())
            {
                Material target;

                if (source.MaterialId == 0)
                {
                    target = new Material();
                    context.Material.Add(target);
                }
                else
                {
                    target = context.Material.First(x => x.MaterialId == source.MaterialId);
                }

                target.Code = source.Code;
                target.Name = source.Name;
                target.MaterialTypeId = source.MaterialTypeId;
                target.MeasurementUnitId = source.MeasurementUnitId;
                target.MinimumStockLevel = source.MinimumStockLevel;
                target.CurrentMarketPrice = source.CurrentMarketPrice;
                target.Description = source.Description;
                target.IsActive = source.IsActive;

                context.SaveChanges();
                return target.MaterialId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Material.FirstOrDefault(x => x.MaterialId == id);
                if (entity != null)
                {
                    context.Material.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
