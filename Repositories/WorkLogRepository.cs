using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class WorkLogRepository : RepositoryBase
    {
        public List<WorkLog> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.WorkLog
                    .AsNoTracking()
                    .Include(x => x.Employee)
                    .Include(x => x.ProductionStage.ProductionOrder)
                    .Include(x => x.ProductionStage.ProductionStageType)
                    .Include(x => x.TechOperation)
                    .OrderByDescending(x => x.WorkStart)
                    .ThenByDescending(x => x.WorkLogId)
                    .ToList();
            }
        }

        public int Save(WorkLog source)
        {
            using (var context = CreateContext())
            {
                WorkLog target;

                if (source.WorkLogId == 0)
                {
                    target = new WorkLog();
                    context.WorkLog.Add(target);
                }
                else
                {
                    target = context.WorkLog.First(x => x.WorkLogId == source.WorkLogId);
                }

                target.ProductionStageId = source.ProductionStageId;
                target.TechOperationId = source.TechOperationId;
                target.EmployeeId = source.EmployeeId;
                target.WorkStart = source.WorkStart == default(DateTime) ? DateTime.Now : source.WorkStart;
                target.WorkEnd = source.WorkEnd == default(DateTime) ? DateTime.Now : source.WorkEnd;
                target.HoursWorked = source.HoursWorked > 0
                    ? source.HoursWorked
                    : (decimal)Math.Max((target.WorkEnd - target.WorkStart).TotalHours, 0);
                target.ProducedQuantity = source.ProducedQuantity;
                target.Notes = source.Notes;

                context.SaveChanges();
                return target.WorkLogId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.WorkLog.FirstOrDefault(x => x.WorkLogId == id);
                if (entity != null)
                {
                    context.WorkLog.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
