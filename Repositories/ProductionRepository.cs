using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Logistic.Helpers;

namespace Logistic.Repositories
{
    public class ProductionRepository : RepositoryBase
    {
        public List<ProductionOrder> GetOrders()
        {
            using (var context = CreateContext())
            {
                return context.ProductionOrder
                    .AsNoTracking()
                    .Include(x => x.Customer)
                    .Include(x => x.Product)
                    .Include(x => x.ProductionOrderStatus)
                    .Include(x => x.ProductionStage.Select(y => y.ProductionStageType))
                    .OrderByDescending(x => x.OrderDate)
                    .ThenByDescending(x => x.ProductionOrderId)
                    .ToList();
            }
        }

        public List<ProductionStage> GetStages(int productionOrderId)
        {
            using (var context = CreateContext())
            {
                return context.ProductionStage
                    .AsNoTracking()
                    .Include(x => x.Employee)
                    .Include(x => x.Equipment)
                    .Include(x => x.ProductionStageType)
                    .Include(x => x.ProductionStageStatus)
                    .Where(x => x.ProductionOrderId == productionOrderId)
                    .OrderBy(x => x.SequenceNumber)
                    .ToList();
            }
        }

        public int SaveOrder(ProductionOrder source, List<ProductionStage> stages)
        {
            using (var context = CreateContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                ProductionOrder target;

                if (source.ProductionOrderId == 0)
                {
                    target = new ProductionOrder();
                    context.ProductionOrder.Add(target);
                    MapOrder(source, target);
                    context.SaveChanges();

                    foreach (var stage in stages)
                    {
                        context.ProductionStage.Add(CreateStage(target.ProductionOrderId, stage));
                    }
                }
                else
                {
                    target = context.ProductionOrder
                        .Include(x => x.ProductionStage)
                        .First(x => x.ProductionOrderId == source.ProductionOrderId);

                    MapOrder(source, target);

                    foreach (var stage in stages)
                    {
                        if (stage.ProductionStageId == 0)
                        {
                            context.ProductionStage.Add(CreateStage(target.ProductionOrderId, stage));
                            continue;
                        }

                        var targetStage = target.ProductionStage.FirstOrDefault(x => x.ProductionStageId == stage.ProductionStageId);
                        if (targetStage != null)
                        {
                            MapStage(stage, targetStage);
                        }
                    }
                }

                context.SaveChanges();
                transaction.Commit();
                return target.ProductionOrderId;
            }
        }

        public void DeleteOrder(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.ProductionOrder
                    .Include(x => x.ProductionStage.Select(y => y.WorkLog))
                    .Include(x => x.ProductionStage.Select(y => y.EquipmentUsageLog))
                    .Include(x => x.ProductionStage.Select(y => y.QualityDefect))
                    .FirstOrDefault(x => x.ProductionOrderId == id);

                if (entity == null)
                {
                    return;
                }

                if (entity.ProductionStage.Any(x => x.WorkLog.Any() || x.EquipmentUsageLog.Any() || x.QualityDefect.Any()))
                {
                    throw new InvalidOperationException("Нельзя удалить заказ, если по этапам уже есть журналы или дефекты.");
                }

                foreach (var stage in entity.ProductionStage.ToList())
                {
                    context.ProductionStage.Remove(stage);
                }

                context.ProductionOrder.Remove(entity);
                context.SaveChanges();
            }
        }

        private static void MapOrder(ProductionOrder source, ProductionOrder target)
        {
            target.OrderNumber = string.IsNullOrWhiteSpace(source.OrderNumber)
                ? DocumentNumberHelper.Generate("MO")
                : source.OrderNumber.Trim();
            target.CustomerId = source.CustomerId;
            target.ProductId = source.ProductId;
            target.Quantity = source.Quantity;
            target.PriorityLevel = source.PriorityLevel;
            target.OrderDate = source.OrderDate == default(DateTime) ? DateTime.Today : source.OrderDate;
            target.Deadline = source.Deadline;
            target.ProductionOrderStatusId = source.ProductionOrderStatusId;
            target.CreatedByUserId = source.CreatedByUserId;
            target.Notes = source.Notes;
        }

        private static ProductionStage CreateStage(int productionOrderId, ProductionStage source)
        {
            var target = new ProductionStage
            {
                ProductionOrderId = productionOrderId
            };

            MapStage(source, target);
            return target;
        }

        private static void MapStage(ProductionStage source, ProductionStage target)
        {
            target.ProductionStageTypeId = source.ProductionStageTypeId;
            target.SequenceNumber = source.SequenceNumber;
            target.PlannedStart = source.PlannedStart;
            target.PlannedEnd = source.PlannedEnd;
            target.ActualStart = source.ActualStart;
            target.ActualEnd = source.ActualEnd;
            target.ProductionStageStatusId = source.ProductionStageStatusId;
            target.ResponsibleEmployeeId = source.ResponsibleEmployeeId;
            target.PlannedEquipmentId = source.PlannedEquipmentId;
            target.Notes = source.Notes;
        }
    }
}
