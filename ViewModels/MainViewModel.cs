using System.Linq;
using Logistic.Helpers;
using Logistic.Services;

namespace Logistic.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel()
        {
            var currentUserService = CurrentUserService.Instance;
            var currentUser = currentUserService.CurrentUser;

            CurrentUserName = currentUser != null ? currentUser.UserName : "Не определен";
            RolesText = currentUserService.Roles.Any()
                ? string.Join(", ", currentUserService.Roles)
                : "Роли не назначены";

            ShowReferenceTabs = HasAccess("менедж", "manager", "закуп", "склад", "warehouse", "логист", "кадр", "hr", "справ");
            ShowPurchaseTabs = HasAccess("закуп", "склад", "warehouse", "supply", "логист");
            ShowProductionTabs = HasAccess("производ", "production", "цех", "мастер", "master");
            ShowQualityTabs = HasAccess("quality", "qc", "контрол", "отк");
            ShowLogTabs = ShowProductionTabs || ShowQualityTabs;

            if (!ShowReferenceTabs && !ShowPurchaseTabs && !ShowProductionTabs && !ShowQualityTabs)
            {
                ShowReferenceTabs = true;
                ShowPurchaseTabs = true;
                ShowProductionTabs = true;
                ShowQualityTabs = true;
                ShowLogTabs = true;
            }

            ProductViewModel = new ProductViewModel();
            MaterialViewModel = new MaterialViewModel();
            SupplierViewModel = new SupplierViewModel();
            EmployeeViewModel = new EmployeeViewModel();
            EquipmentViewModel = new EquipmentViewModel();
            WarehouseViewModel = new WarehouseViewModel();
            PurchaseViewModel = new PurchaseViewModel();
            ProductionViewModel = new ProductionViewModel();
            QualityDefectViewModel = new QualityDefectViewModel();
            WorkLogViewModel = new WorkLogViewModel();
            EquipmentUsageLogViewModel = new EquipmentUsageLogViewModel();
        }

        public string CurrentUserName { get; }

        public string RolesText { get; }

        public bool ShowReferenceTabs { get; private set; }

        public bool ShowPurchaseTabs { get; private set; }

        public bool ShowProductionTabs { get; private set; }

        public bool ShowQualityTabs { get; private set; }

        public bool ShowLogTabs { get; private set; }

        public ProductViewModel ProductViewModel { get; }

        public MaterialViewModel MaterialViewModel { get; }

        public SupplierViewModel SupplierViewModel { get; }

        public EmployeeViewModel EmployeeViewModel { get; }

        public EquipmentViewModel EquipmentViewModel { get; }

        public WarehouseViewModel WarehouseViewModel { get; }

        public PurchaseViewModel PurchaseViewModel { get; }

        public ProductionViewModel ProductionViewModel { get; }

        public QualityDefectViewModel QualityDefectViewModel { get; }

        public WorkLogViewModel WorkLogViewModel { get; }

        public EquipmentUsageLogViewModel EquipmentUsageLogViewModel { get; }

        private static bool HasAccess(params string[] keywords)
        {
            var roles = CurrentUserService.Instance.Roles;
            if (!roles.Any())
            {
                return true;
            }

            if (roles.Any(x => TextMatchHelper.ContainsAny(x, "admin", "админ", "директор", "administrator")))
            {
                return true;
            }

            return roles.Any(role => TextMatchHelper.ContainsAny(role, keywords));
        }
    }
}
