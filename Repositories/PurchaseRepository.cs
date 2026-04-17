using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Logistic.Helpers;

namespace Logistic.Repositories
{
    public class PurchaseRepository : RepositoryBase
    {
        public List<PurchaseOrder> GetOrders()
        {
            using (var context = CreateContext())
            {
                return context.PurchaseOrder
                    .AsNoTracking()
                    .Include(x => x.Supplier)
                    .Include(x => x.PurchaseOrderStatus)
                    .Include(x => x.PurchaseOrderItem.Select(y => y.Material))
                    .Include(x => x.PurchaseReceipt)
                    .OrderByDescending(x => x.OrderDate)
                    .ThenByDescending(x => x.PurchaseOrderId)
                    .ToList();
            }
        }

        public List<StockBalance> GetStockBalances()
        {
            using (var context = CreateContext())
            {
                return context.StockBalance
                    .AsNoTracking()
                    .Include(x => x.Material.MeasurementUnit)
                    .Include(x => x.Warehouse)
                    .OrderBy(x => x.Warehouse.Name)
                    .ThenBy(x => x.Material.Name)
                    .ToList();
            }
        }

        public List<ReceiptDraftItem> BuildReceiptDraftItems(int purchaseOrderId)
        {
            using (var context = CreateContext())
            {
                var items = context.PurchaseOrderItem
                    .AsNoTracking()
                    .Include(x => x.Material)
                    .Include(x => x.PurchaseReceiptItem)
                    .Where(x => x.PurchaseOrderId == purchaseOrderId)
                    .OrderBy(x => x.PurchaseOrderItemId)
                    .ToList();

                return items.Select(x =>
                {
                    var alreadyReceived = x.PurchaseReceiptItem.Sum(y => y.ReceivedQuantity);
                    var remaining = x.OrderedQuantity - alreadyReceived;
                    if (remaining < 0)
                    {
                        remaining = 0;
                    }

                    return new ReceiptDraftItem
                    {
                        PurchaseOrderItemId = x.PurchaseOrderItemId,
                        MaterialId = x.MaterialId,
                        MaterialName = x.Material != null ? x.Material.Name : string.Empty,
                        OrderedQuantity = x.OrderedQuantity,
                        AlreadyReceived = alreadyReceived,
                        RemainingQuantity = remaining,
                        ReceiveQuantity = remaining,
                        AcceptedQuantity = remaining,
                        DefectiveQuantity = 0,
                        UnitPrice = x.UnitPrice,
                        Notes = string.Empty
                    };
                }).ToList();
            }
        }

        public int SaveOrder(PurchaseOrder source, List<PurchaseOrderItem> items)
        {
            using (var context = CreateContext())
            {
                PurchaseOrder target;

                if (source.PurchaseOrderId == 0)
                {
                    target = new PurchaseOrder();
                    context.PurchaseOrder.Add(target);
                    MapOrder(source, target);
                    context.SaveChanges();

                    foreach (var item in items)
                    {
                        context.PurchaseOrderItem.Add(CreateOrderItem(target.PurchaseOrderId, item));
                    }
                }
                else
                {
                    target = context.PurchaseOrder
                        .Include(x => x.PurchaseOrderItem.Select(y => y.PurchaseReceiptItem))
                        .Include(x => x.PurchaseReceipt)
                        .First(x => x.PurchaseOrderId == source.PurchaseOrderId);

                    MapOrder(source, target);

                    if (!target.PurchaseReceipt.Any())
                    {
                        foreach (var existingItem in target.PurchaseOrderItem.ToList())
                        {
                            context.PurchaseOrderItem.Remove(existingItem);
                        }

                        foreach (var item in items)
                        {
                            context.PurchaseOrderItem.Add(CreateOrderItem(target.PurchaseOrderId, item));
                        }
                    }
                    else
                    {
                        foreach (var item in items.Where(x => x.PurchaseOrderItemId > 0))
                        {
                            var targetItem = target.PurchaseOrderItem.FirstOrDefault(x => x.PurchaseOrderItemId == item.PurchaseOrderItemId);
                            if (targetItem == null)
                            {
                                continue;
                            }

                            if (!targetItem.PurchaseReceiptItem.Any())
                            {
                                targetItem.MaterialId = item.MaterialId;
                                targetItem.OrderedQuantity = item.OrderedQuantity;
                            }

                            targetItem.UnitPrice = item.UnitPrice;
                            targetItem.LineDiscountPercent = item.LineDiscountPercent;
                            targetItem.ExpectedDeliveryDate = item.ExpectedDeliveryDate;
                        }
                    }
                }

                context.SaveChanges();
                return target.PurchaseOrderId;
            }
        }

        public int SaveReceipt(int purchaseOrderId, int warehouseId, DateTime receiptDate, string notes, int? receivedByUserId, List<ReceiptDraftItem> items)
        {
            using (var context = CreateContext())
            using (var transaction = context.Database.BeginTransaction())
            {
                var purchaseOrder = context.PurchaseOrder
                    .Include(x => x.PurchaseOrderItem.Select(y => y.PurchaseReceiptItem))
                    .First(x => x.PurchaseOrderId == purchaseOrderId);

                var receipt = new PurchaseReceipt
                {
                    PurchaseOrderId = purchaseOrderId,
                    ReceiptNumber = DocumentNumberHelper.Generate("PR"),
                    ReceiptDate = receiptDate,
                    WarehouseId = warehouseId,
                    ReceivedByUserId = receivedByUserId,
                    Notes = notes
                };

                context.PurchaseReceipt.Add(receipt);
                context.SaveChanges();

                var defectStatusId = GetDefaultDefectResolutionStatusId(context);

                foreach (var sourceItem in items.Where(x => x.ReceiveQuantity > 0 || x.AcceptedQuantity > 0 || x.DefectiveQuantity > 0))
                {
                    var receivedQuantity = sourceItem.ReceiveQuantity;
                    if (receivedQuantity <= 0)
                    {
                        receivedQuantity = sourceItem.AcceptedQuantity + sourceItem.DefectiveQuantity;
                    }

                    var acceptedQuantity = sourceItem.AcceptedQuantity;
                    if (acceptedQuantity <= 0 && receivedQuantity >= sourceItem.DefectiveQuantity)
                    {
                        acceptedQuantity = receivedQuantity - sourceItem.DefectiveQuantity;
                    }

                    if (acceptedQuantity < 0)
                    {
                        acceptedQuantity = 0;
                    }

                    if (acceptedQuantity + sourceItem.DefectiveQuantity > receivedQuantity)
                    {
                        throw new InvalidOperationException("Принятое количество и брак не могут быть больше полученного количества.");
                    }

                    var receiptItem = new PurchaseReceiptItem
                    {
                        PurchaseReceiptId = receipt.PurchaseReceiptId,
                        PurchaseOrderItemId = sourceItem.PurchaseOrderItemId,
                        MaterialId = sourceItem.MaterialId,
                        ReceivedQuantity = receivedQuantity,
                        AcceptedQuantity = acceptedQuantity,
                        DefectiveQuantity = sourceItem.DefectiveQuantity,
                        UnitPrice = sourceItem.UnitPrice,
                        Notes = sourceItem.Notes
                    };

                    context.PurchaseReceiptItem.Add(receiptItem);
                    context.SaveChanges();

                    if (acceptedQuantity > 0)
                    {
                        var stock = context.StockBalance.FirstOrDefault(x =>
                            x.WarehouseId == warehouseId &&
                            x.MaterialId == sourceItem.MaterialId);

                        if (stock == null)
                        {
                            stock = new StockBalance
                            {
                                WarehouseId = warehouseId,
                                MaterialId = sourceItem.MaterialId,
                                Quantity = 0,
                                ReservedQuantity = 0,
                                LastUpdatedAt = DateTime.Now
                            };
                            context.StockBalance.Add(stock);
                        }

                        stock.Quantity += acceptedQuantity;
                        stock.LastUpdatedAt = DateTime.Now;
                    }

                    if (sourceItem.DefectiveQuantity > 0)
                    {
                        context.QualityDefect.Add(new QualityDefect
                        {
                            DefectNumber = DocumentNumberHelper.Generate("DEF"),
                            PurchaseReceiptItemId = receiptItem.PurchaseReceiptItemId,
                            MaterialId = sourceItem.MaterialId,
                            DefectDate = DateTime.Now,
                            DefectQuantity = sourceItem.DefectiveQuantity,
                            Description = string.IsNullOrWhiteSpace(sourceItem.Notes)
                                ? "Брак, выявленный при приемке"
                                : sourceItem.Notes,
                            DefectResolutionStatusId = defectStatusId,
                            Decision = "Требуется решение по браку",
                            ReworkRequired = false,
                            CostImpact = 0
                        });
                    }
                }

                var completedStatusId = GetCompletedPurchaseOrderStatusId(context);
                if (completedStatusId.HasValue)
                {
                    var isCompleted = purchaseOrder.PurchaseOrderItem.All(item =>
                    {
                        var newAmount = items
                            .Where(x => x.PurchaseOrderItemId == item.PurchaseOrderItemId)
                            .Sum(x => x.ReceiveQuantity > 0 ? x.ReceiveQuantity : x.AcceptedQuantity + x.DefectiveQuantity);
                        var oldAmount = item.PurchaseReceiptItem.Sum(x => x.ReceivedQuantity);
                        return oldAmount + newAmount >= item.OrderedQuantity;
                    });

                    if (isCompleted)
                    {
                        purchaseOrder.PurchaseOrderStatusId = completedStatusId.Value;
                    }
                }

                context.SaveChanges();
                transaction.Commit();
                return receipt.PurchaseReceiptId;
            }
        }

        public void DeleteOrder(int id)
        {
            using (var context = CreateContext())
            {
                var entity = context.PurchaseOrder
                    .Include(x => x.PurchaseReceipt)
                    .Include(x => x.PurchaseOrderItem)
                    .FirstOrDefault(x => x.PurchaseOrderId == id);

                if (entity == null)
                {
                    return;
                }

                if (entity.PurchaseReceipt.Any())
                {
                    throw new InvalidOperationException("Нельзя удалить заказ, по которому уже есть приемка.");
                }

                foreach (var item in entity.PurchaseOrderItem.ToList())
                {
                    context.PurchaseOrderItem.Remove(item);
                }

                context.PurchaseOrder.Remove(entity);
                context.SaveChanges();
            }
        }

        private static void MapOrder(PurchaseOrder source, PurchaseOrder target)
        {
            target.OrderNumber = string.IsNullOrWhiteSpace(source.OrderNumber)
                ? DocumentNumberHelper.Generate("PO")
                : source.OrderNumber.Trim();
            target.SupplierId = source.SupplierId;
            target.OrderDate = source.OrderDate == default(DateTime) ? DateTime.Today : source.OrderDate;
            target.ExpectedDeliveryDate = source.ExpectedDeliveryDate;
            target.PurchaseOrderStatusId = source.PurchaseOrderStatusId;
            target.PaymentTerms = source.PaymentTerms;
            target.DiscountPercent = source.DiscountPercent;
            target.Notes = source.Notes;
            target.CreatedByUserId = source.CreatedByUserId;
        }

        private static PurchaseOrderItem CreateOrderItem(int purchaseOrderId, PurchaseOrderItem source)
        {
            return new PurchaseOrderItem
            {
                PurchaseOrderId = purchaseOrderId,
                MaterialId = source.MaterialId,
                OrderedQuantity = source.OrderedQuantity,
                UnitPrice = source.UnitPrice,
                LineDiscountPercent = source.LineDiscountPercent,
                ExpectedDeliveryDate = source.ExpectedDeliveryDate
            };
        }

        private static int GetDefaultDefectResolutionStatusId(IntegratedProductionLogisticsDBEntities context)
        {
            var statuses = context.DefectResolutionStatus.ToList();
            var status = statuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "нов", "откры", "new", "open"));
            if (status == null)
            {
                status = statuses.First();
            }

            return status.DefectResolutionStatusId;
        }

        private static int? GetCompletedPurchaseOrderStatusId(IntegratedProductionLogisticsDBEntities context)
        {
            var statuses = context.PurchaseOrderStatus.ToList();
            var status = statuses.FirstOrDefault(x => TextMatchHelper.ContainsAny(x.Name, "выполн", "закры", "получ", "received", "complete", "closed"));
            return status != null ? (int?)status.PurchaseOrderStatusId : null;
        }
    }
}
