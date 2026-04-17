using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Logistic.Helpers;

namespace Logistic.Repositories
{
    public class QualityDefectRepository : RepositoryBase
    {
        public List<QualityDefect> GetAll()
        {
            using (var context = CreateContext())
            {
                return context.QualityDefect
                    .AsNoTracking()
                    .Include(x => x.DefectResolutionStatus)
                    .Include(x => x.Employee)
                    .Include(x => x.Material)
                    .Include(x => x.Product)
                    .Include(x => x.ProductionStage.ProductionOrder)
                    .Include(x => x.ProductionStage.ProductionStageType)
                    .Include(x => x.PurchaseReceiptItem.Material)
                    .Include(x => x.PurchaseReceiptItem.PurchaseReceipt)
                    .OrderByDescending(x => x.DefectDate)
                    .ThenByDescending(x => x.QualityDefectId)
                    .ToList();
            }
        }

        public int Save(QualityDefect source)
        {
            using (var context = CreateContext())
            {
                QualityDefect target;

                if (source.QualityDefectId == 0)
                {
                    target = new QualityDefect();
                    context.QualityDefect.Add(target);
                }
                else
                {
                    target = context.QualityDefect.First(x => x.QualityDefectId == source.QualityDefectId);
                }

                target.DefectNumber = string.IsNullOrWhiteSpace(source.DefectNumber)
                    ? DocumentNumberHelper.Generate("DEF")
                    : source.DefectNumber.Trim();
                target.ProductionStageId = source.ProductionStageId;
                target.PurchaseReceiptItemId = source.PurchaseReceiptItemId;
                target.MaterialId = source.MaterialId;
                target.ProductId = source.ProductId;
                target.DetectedByEmployeeId = source.DetectedByEmployeeId;
                target.DefectDate = source.DefectDate == default(DateTime) ? DateTime.Today : source.DefectDate;
                target.DefectQuantity = source.DefectQuantity;
                target.Description = source.Description;
                target.DefectResolutionStatusId = source.DefectResolutionStatusId;
                target.Decision = source.Decision;
                target.ReworkRequired = source.ReworkRequired;
                target.CostImpact = source.CostImpact;

                context.SaveChanges();
                return target.QualityDefectId;
            }
        }

        public void Delete(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.QualityDefect.FirstOrDefault(x => x.QualityDefectId == id);
                if (entity != null)
                {
                    context.QualityDefect.Remove(entity);
                    context.SaveChanges();
                }
            }
        }
    }
}
