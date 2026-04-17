using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Logistic.Repositories
{
    public class LookupRepository : RepositoryBase
    {
        public List<ProductCategory> GetProductCategories()
        {
            using (var context = CreateContext())
            {
                return context.ProductCategory.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<MeasurementUnit> GetMeasurementUnits()
        {
            using (var context = CreateContext())
            {
                return context.MeasurementUnit.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<ProductStatus> GetProductStatuses()
        {
            using (var context = CreateContext())
            {
                return context.ProductStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<MaterialType> GetMaterialTypes()
        {
            using (var context = CreateContext())
            {
                return context.MaterialType.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Department> GetDepartments()
        {
            using (var context = CreateContext())
            {
                return context.Department.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<WageType> GetWageTypes()
        {
            using (var context = CreateContext())
            {
                return context.WageType.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<EmployeeStatus> GetEmployeeStatuses()
        {
            using (var context = CreateContext())
            {
                return context.EmployeeStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<EquipmentType> GetEquipmentTypes()
        {
            using (var context = CreateContext())
            {
                return context.EquipmentType.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<EquipmentStatus> GetEquipmentStatuses()
        {
            using (var context = CreateContext())
            {
                return context.EquipmentStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<WarehouseType> GetWarehouseTypes()
        {
            using (var context = CreateContext())
            {
                return context.WarehouseType.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Supplier> GetSuppliers()
        {
            using (var context = CreateContext())
            {
                return context.Supplier.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Material> GetMaterials()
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

        public List<Warehouse> GetWarehouses()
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

        public List<PurchaseOrderStatus> GetPurchaseOrderStatuses()
        {
            using (var context = CreateContext())
            {
                return context.PurchaseOrderStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Customer> GetCustomers()
        {
            using (var context = CreateContext())
            {
                return context.Customer.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Product> GetProducts()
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

        public List<ProductionOrderStatus> GetProductionOrderStatuses()
        {
            using (var context = CreateContext())
            {
                return context.ProductionOrderStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<ProductionStageType> GetProductionStageTypes()
        {
            using (var context = CreateContext())
            {
                return context.ProductionStageType
                    .AsNoTracking()
                    .OrderBy(x => x.SequenceDefault)
                    .ThenBy(x => x.Name)
                    .ToList();
            }
        }

        public List<ProductionStageStatus> GetProductionStageStatuses()
        {
            using (var context = CreateContext())
            {
                return context.ProductionStageStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<Employee> GetEmployees()
        {
            using (var context = CreateContext())
            {
                return context.Employee
                    .AsNoTracking()
                    .Include(x => x.Department)
                    .Include(x => x.WageType)
                    .Include(x => x.EmployeeStatus)
                    .OrderBy(x => x.FullName)
                    .ToList();
            }
        }

        public List<Equipment> GetEquipment()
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

        public List<DefectResolutionStatus> GetDefectResolutionStatuses()
        {
            using (var context = CreateContext())
            {
                return context.DefectResolutionStatus.AsNoTracking().OrderBy(x => x.Name).ToList();
            }
        }

        public List<ProductionStage> GetProductionStages()
        {
            using (var context = CreateContext())
            {
                return context.ProductionStage
                    .AsNoTracking()
                    .Include(x => x.ProductionOrder)
                    .Include(x => x.ProductionStageType)
                    .Include(x => x.ProductionStageStatus)
                    .OrderByDescending(x => x.ProductionOrderId)
                    .ThenBy(x => x.SequenceNumber)
                    .ToList();
            }
        }

        public List<PurchaseReceiptItem> GetPurchaseReceiptItems()
        {
            using (var context = CreateContext())
            {
                return context.PurchaseReceiptItem
                    .AsNoTracking()
                    .Include(x => x.Material)
                    .Include(x => x.PurchaseReceipt)
                    .OrderByDescending(x => x.PurchaseReceipt.ReceiptDate)
                    .ThenBy(x => x.Material.Name)
                    .ToList();
            }
        }

        public List<TechOperation> GetTechOperations()
        {
            using (var context = CreateContext())
            {
                return context.TechOperation.AsNoTracking().OrderBy(x => x.OperationName).ToList();
            }
        }
    }
}
