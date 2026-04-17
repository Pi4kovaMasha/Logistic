using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class WarehouseRepository : RepositoryBase
    {
        public List<Warehouse> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Warehouse
                    .AsNoTracking()
                    .Include(x => x.WarehouseType)
                    .OrderBy(x => x.Name)
                    .ToList();
            }
        }

        public int Save(Warehouse source)
        {
            using (var context = CreateContext())
            {
                Warehouse target;

                if (source.WarehouseId == 0)
                {
                    target = new Warehouse();
                    context.Warehouse.Add(target);
                }
                else
                {
                    target = context.Warehouse.First(x => x.WarehouseId == source.WarehouseId);
                }

                target.Name = source.Name;
                target.WarehouseTypeId = source.WarehouseTypeId;
                target.Location = source.Location;
                target.IsActive = source.IsActive;

                context.SaveChanges();
                return target.WarehouseId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Warehouse.FirstOrDefault(x => x.WarehouseId == id);
                if (entity != null)
                {
                    context.Warehouse.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
