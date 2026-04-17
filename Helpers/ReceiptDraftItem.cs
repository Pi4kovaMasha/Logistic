namespace Logistic.Helpers
{
    public class ReceiptDraftItem
    {
        public int PurchaseOrderItemId { get; set; }

        public int MaterialId { get; set; }

        public string MaterialName { get; set; }

        public decimal OrderedQuantity { get; set; }

        public decimal AlreadyReceived { get; set; }

        public decimal RemainingQuantity { get; set; }

        public decimal ReceiveQuantity { get; set; }

        public decimal AcceptedQuantity { get; set; }

        public decimal DefectiveQuantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string Notes { get; set; }
    }
}
