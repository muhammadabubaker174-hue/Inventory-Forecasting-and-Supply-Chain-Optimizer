using System;
namespace InventoryOptimizer.Models
{
    public abstract class Product
    {
        private int    currentStock;
        private double _averageDailyDemand;
        private double _unitCost;

        public int   ProductId   { get; set; }
        public string ? SKU         { get; set; } 
        public string ? Name        { get; set; } 
        public string ? Category    { get; set; } 
        public int    VendorId    { get; set; }


       public int CurrentStock
{
    get
    {
        return currentStock;
    }
    set
    {
        if (value >= 0)
        {
            currentStock = value;
        }
        else
        {
            throw new ArgumentOutOfRangeException();
        }
    }
}
        public double AverageDailyDemand
        {
            get => _averageDailyDemand;
            set => _averageDailyDemand = value >= 0
                ? value
                : throw new ArgumentOutOfRangeException(nameof(AverageDailyDemand), "Demand cannot be negative.");
        }

        public double UnitCost
        {
            get => _unitCost;
            set => _unitCost = value >= 0
                ? value
                : throw new ArgumentOutOfRangeException(nameof(UnitCost), "Cost cannot be negative.");
        }

        public double OrderingCostPerOrder { get; set; } 
        public double HoldingCostPerUnit   { get; set; }   
        public int    LeadTimeDays         { get; set; }   

        public DemandTrend DemandTrend { get; set; } = DemandTrend.Stable;


        public abstract int MaxStorageDays { get; }

   
        public abstract string ProductType { get; }

        public override string ToString() =>
            $"[{ProductType}] {SKU} — {Name}  (Stock: {CurrentStock})";
    }


    public enum DemandTrend
    {
        HotSeller,   
        Stable,      
        DeadStock   
    }
}