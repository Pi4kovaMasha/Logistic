using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class EquipmentRepository : RepositoryBase
    {
        public List<Equipment> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.Equipment
                    .AsNoTracking()
                    .Include(x => x.EquipmentType)
                    .Include(x => x.EquipmentStatus)
                    .Include(x => x.Warehouse)
                    .OrderBy(x => x.Model)
                    .ToList();
            }
        }

        public int Save(Equipment source)
        {
            using (var context = CreateContext())
            {
                Equipment target;

                if (source.EquipmentId == 0)
                {
                    target = new Equipment();
                    context.Equipment.Add(target);
                }
                else
                {
                    target = context.Equipment.First(x => x.EquipmentId == source.EquipmentId);
                }

                target.InventoryNumber = source.InventoryNumber;
                target.Model = source.Model;
                target.EquipmentTypeId = source.EquipmentTypeId;
                target.TechnicalCharacteristics = source.TechnicalCharacteristics;
                target.CommissionDate = source.CommissionDate == default(System.DateTime)
                    ? System.DateTime.Today
                    : source.CommissionDate;
                target.EquipmentStatusId = source.EquipmentStatusId;
                target.PreventiveMaintenanceIntervalDays = source.PreventiveMaintenanceIntervalDays;
                target.LastMaintenanceDate = source.LastMaintenanceDate;
                target.NextMaintenanceDate = source.NextMaintenanceDate;
                target.HourlyOperatingCost = source.HourlyOperatingCost;
                target.CurrentWarehouseId = source.CurrentWarehouseId;

                context.SaveChanges();
                return target.EquipmentId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.Equipment.FirstOrDefault(x => x.EquipmentId == id);
                if (entity != null)
                {
                    context.Equipment.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
