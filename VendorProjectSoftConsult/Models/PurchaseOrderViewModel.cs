using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VendorProjectSoftConsult.Models
{
    public class PurchaseOrderViewModel
    {

        public int PONumber { get; set; } 

        public string Vendor_Name { get; set; }
        
        public string Vendor_CompanyName { get; set; }

        public string Vendor_Address { get; set; }

        public string Vendor_Phone { get; set; }

        public string Vendor_Email { get; set; }

        public  string Customer_Name { get; set; }

        public string Customer_CompanyName { get; set; }

        public string Customer_Address { get; set; }

        public string Customer_Phone { get; set; }

        public string Customer_Email { get; set; }

        public List<PurOrder> Orders { get; set; }
        public List<PurOrderSummary> Summaries { get; set; }
        public List<PurOrderDetail> Details { get; set; }
    }
    public class PurOrder
    {
        public int PONumber { get; set; }
        public DateTime Order_Date { get; set; }
        public int Pur_VendorID { get; set; }
        public int Pur_CustomerID { get; set; }
        public string Order_ShippingTerms { get; set; }
        public string Order_ShippingMethod { get; set; }
        public DateTime Order_DeliveryDate { get; set; }
        public string Order_Note { get; set; }
    }

    public class PurOrderSummary
    {
        public int OrderSummary_ID { get; set; }
        public int Pur_PONumber { get; set; }
        public decimal OrderSummary_Subtotal { get; set; }
        public decimal OrderSummary_DiscountPercent { get; set; }
        public decimal OrderSummary_DiscountAmount { get; set; }
        public decimal OrderSummary_SalesTaxPercent { get; set; }
        public decimal OrderSummary_SalesTaxAmount { get; set; }
        public decimal OrderSummary_OtherCost { get; set; }
        public decimal OrderSummary_ShippingHandling { get; set; }
        public decimal OrderSummary_TotalAmount { get; set; }
    }

    public class PurOrderDetail
    {
        public int OrderDetail_ID { get; set; }
        public int Pur_PONumber { get; set; }
        public string OrderDetail_Code { get; set; }
        public string OrderDetail_ProductDescription { get; set; }
        public int OrderDetail_Quantity { get; set; }
        public decimal OrderDetail_UnitPrice { get; set; }
        public decimal OrderDetail_Amount { get; set; }
    }
}