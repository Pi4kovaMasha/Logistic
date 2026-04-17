using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class EquipmentUsageLogRepository : RepositoryBase
    {
        public List<EquipmentUsageLog> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.EquipmentUsageLog
                    .AsNoTracking()
                    .Include(x => x.Equipment)
                    .Include(x => x.ProductionStage.ProductionOrder)
                    .Include(x => x.ProductionStage.ProductionStageType)
                    .Include(x => x.TechOperation)
                    .OrderByDescending(x => x.UsageStart)
                    .ThenByDescending(x => x.EquipmentUsageLogId)
                    .ToList();
            }
        }

        public int Save(EquipmentUsageLog source)
        {
            using (var context = CreateContext())
            {
                EquipmentUsageLog target;

                if (source.EquipmentUsageLogId == 0)
                {
                    target = new EquipmentUsageLog();
                    context.EquipmentUsageLog.Add(target);
                }
                else
                {
                    target = context.EquipmentUsageLog.First(x => x.EquipmentUsageLogId == source.EquipmentUsageLogId);
                }

                target.ProductionStageId = source.ProductionStageId;
                target.TechOperationId = source.TechOperationId;
                target.EquipmentId = source.EquipmentId;
                target.UsageStart = source.UsageStart == default(DateTime) ? DateTime.Now : source.UsageStart;
                target.UsageEnd = source.UsageEnd == default(DateTime) ? DateTime.Now : source.UsageEnd;
                target.HoursUsed = source.HoursUsed > 0
                    ? source.HoursUsed
                    : (decimal)Math.Max((target.UsageEnd - target.UsageStart).TotalHours, 0);
                target.Notes = source.Notes;

                context.SaveChanges();
                return target.EquipmentUsageLogId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.EquipmentUsageLog.FirstOrDefault(x => x.EquipmentUsageLogId == id);
                if (entity != null)
                {
                    context.EquipmentUsageLog.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
