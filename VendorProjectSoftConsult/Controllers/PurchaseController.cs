using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VendorProjectSoftConsult.Models;
using System.Net;

namespace VendorProjectSoftConsult.Controllers
{   
    public class PurchaseController : Controller
    {
        // GET: Purchase
        [HttpGet]
        public ActionResult Index(int PONumber = 1)
        {

            PurchaseOrderViewModel model = new PurchaseOrderViewModel
            {
                Orders = new List<PurOrder>(),
                Summaries = new List<PurOrderSummary>(),
                Details = new List<PurOrderDetail>()
            };

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("stpPur_Purchase", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nIsUpdate", 0);    // getting the data from database
                //cmd.Parameters.AddWithValue("@nS_PONumber", PONumber);

                var ponParam = new SqlParameter("@nS_PONumber", SqlDbType.Int)
                {
                    Direction = ParameterDirection.InputOutput,
                    Precision = 18,
                    Scale = 0,
                    Value = PONumber
                };
                cmd.Parameters.Add(ponParam);

                // Add empty/default parameters for the rest (required for SQL to compile)
                cmd.Parameters.AddWithValue("@dS_Date", DBNull.Value);
                cmd.Parameters.AddWithValue("@nS_VendorID", DBNull.Value);
                cmd.Parameters.AddWithValue("@nS_CustomerID", DBNull.Value);
                cmd.Parameters.AddWithValue("@sS_ShippingTerms", DBNull.Value);
                cmd.Parameters.AddWithValue("@sS_ShippingMethod", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_DeliveryDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@sS_Note", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_Subtotal", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_DiscountPercent", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_SalesTaxPercent", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_OtherCost", DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_ShippingHandling", DBNull.Value);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // 1. Orders
                    while (reader.Read())
                    {
                        model.Orders.Add(new PurOrder
                        {
                            Order_Date = Convert.ToDateTime(reader["Order_Date"]),
                            Pur_VendorID = Convert.ToInt32(reader["Pur_VendorID"]),
                            Pur_CustomerID = Convert.ToInt32(reader["Pur_CustomerID"]),
                            Order_ShippingTerms = reader["Order_ShippingTerms"].ToString(),
                            Order_ShippingMethod = reader["Order_ShippingMethod"].ToString(),
                            Order_DeliveryDate = Convert.ToDateTime(reader["Order_DeliveryDate"]),
                            Order_Note = reader["Order_Note"].ToString()
                        });
                    }

                    // 2. Summary
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            model.Summaries.Add(new PurOrderSummary
                            {
                                OrderSummary_ID = Convert.ToInt32(reader["OrderSummary_ID"]),
                                Pur_PONumber = Convert.ToInt32(reader["Pur_PONumber"]),
                                OrderSummary_Subtotal = Convert.ToDecimal(reader["OrderSummary_Subtotal"]),
                                OrderSummary_DiscountPercent = Convert.ToDecimal(reader["OrderSummary_DiscountPercent"]),
                                OrderSummary_DiscountAmount = Convert.ToDecimal(reader["OrderSummary_DiscountAmount"]),
                                OrderSummary_SalesTaxPercent = Convert.ToDecimal(reader["OrderSummary_SalesTaxPercent"]),
                                OrderSummary_SalesTaxAmount = Convert.ToDecimal(reader["OrderSummary_SalesTaxAmount"]),
                                OrderSummary_OtherCost = Convert.ToDecimal(reader["OrderSummary_OtherCost"]),
                                OrderSummary_ShippingHandling = Convert.ToDecimal(reader["OrderSummary_ShippingHandling"]),
                                OrderSummary_TotalAmount = Convert.ToDecimal(reader["OrderSummary_TotalAmount"])
                            });
                        }
                    }

                    // 3. Details
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            model.Details.Add(new PurOrderDetail
                            {
                                OrderDetail_ID = Convert.ToInt32(reader["OrderDetail_ID"]),
                                Pur_PONumber = Convert.ToInt32(reader["Pur_PONumber"]),
                                OrderDetail_Code = reader["OrderDetail_Code"].ToString(),
                                OrderDetail_ProductDescription = reader["OrderDetail_ProductDescription"].ToString(),
                                OrderDetail_Quantity = Convert.ToInt32(reader["OrderDetail_Quantity"]),
                                OrderDetail_UnitPrice = Convert.ToDecimal(reader["OrderDetail_UnitPrice"]),
                                OrderDetail_Amount = Convert.ToDecimal(reader["OrderDetail_Amount"])
                            });
                        }
                    }

                    // 4. Vendor
                    if (reader.NextResult() && reader.Read())
                    {
                        model.Vendor_Name = reader["Vendor_Name"].ToString();
                        model.Vendor_CompanyName = reader["Vendor_CompanyName"].ToString();
                        model.Vendor_Address = reader["Vendor_Address"].ToString();
                        model.Vendor_Phone = reader["Vendor_Phone"].ToString();
                        model.Vendor_Email = reader["Vendor_Email"].ToString();
                    }

                    // 5. Customer
                    if (reader.NextResult() && reader.Read())
                    {
                        model.Customer_Name = reader["Customer_Name"].ToString();
                        model.Customer_CompanyName = reader["Customer_CompanyName"].ToString();
                        model.Customer_Address = reader["Customer_Address"].ToString();
                        model.Customer_Phone = reader["Customer_Phone"].ToString();
                        model.Customer_Email = reader["Customer_Email"].ToString();
                    }
                }

                if (ponParam.Value != DBNull.Value)
                {
                    model.PONumber = Convert.ToInt32(ponParam.Value);
                }

            }

            return View(model);
        }
           
           
        [HttpPost]
        public ActionResult Save(PurchaseOrderViewModel model)
        {
            if (model == null || model.Orders == null || !model.Orders.Any() || model.Summaries == null || !model.Summaries.Any())
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Incomplete data");
            }

            var order = model.Orders.First();
            var summary = model.Summaries.First();

            order.PONumber = model.PONumber;
            


            // Create DataTable for TVP
            DataTable detailTable = new DataTable();
            detailTable.Columns.Add("OrderDetail_Code", typeof(string));
            detailTable.Columns.Add("OrderDetail_ProductDescription", typeof(string));
            detailTable.Columns.Add("OrderDetail_Quantity", typeof(int));
            detailTable.Columns.Add("OrderDetail_UnitPrice", typeof(decimal));

            foreach (var detail in model.Details)
            {
                detailTable.Rows.Add(
                    detail.OrderDetail_Code,
                    detail.OrderDetail_ProductDescription,
                    detail.OrderDetail_Quantity,
                    detail.OrderDetail_UnitPrice
                );
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("stpPur_Purchase", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ✅ Determine Insert (2) or Update (1)
                bool isUpdate = model.PONumber > 0;
                int nIsUpdate = isUpdate ? 1 : 2;
                cmd.Parameters.AddWithValue("@nIsUpdate", nIsUpdate);

                cmd.Parameters.AddWithValue("@dS_Date", order.Order_Date);
                cmd.Parameters.AddWithValue("@nS_VendorID", order.Pur_VendorID);
                cmd.Parameters.AddWithValue("@nS_CustomerID", order.Pur_CustomerID);
                cmd.Parameters.AddWithValue("@sS_ShippingTerms", order.Order_ShippingTerms ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@sS_ShippingMethod", order.Order_ShippingMethod ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@dS_DeliveryDate", order.Order_DeliveryDate);
                cmd.Parameters.AddWithValue("@sS_Note", order.Order_Note ?? (object)DBNull.Value);

                cmd.Parameters.AddWithValue("@dS_Subtotal", summary.OrderSummary_Subtotal);
                cmd.Parameters.AddWithValue("@dS_DiscountPercent", summary.OrderSummary_DiscountPercent);
                cmd.Parameters.AddWithValue("@dS_SalesTaxPercent", summary.OrderSummary_SalesTaxPercent);
                cmd.Parameters.AddWithValue("@dS_OtherCost", summary.OrderSummary_OtherCost);
                cmd.Parameters.AddWithValue("@dS_ShippingHandling", summary.OrderSummary_ShippingHandling);

                // OUTPUT parameter for PONumber (for insert case)
                SqlParameter poNumberParam = new SqlParameter("@nS_PONumber", SqlDbType.Decimal)
                {
                    Direction = isUpdate ? ParameterDirection.Input : ParameterDirection.Output,
                    Precision = 18,
                    Scale = 0,
                    Value = isUpdate ? (object)order.PONumber : DBNull.Value
                };
                cmd.Parameters.Add(poNumberParam);

                // TVP
                SqlParameter tvpParam = cmd.Parameters.AddWithValue("@OrderDetails", detailTable);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.PurOrderDetailType";

                con.Open();
                cmd.ExecuteNonQuery();

                // Get inserted PO number
                if (!isUpdate && poNumberParam.Value != DBNull.Value)
                {
                    model.PONumber = Convert.ToInt32(poNumberParam.Value);
                }
            }

            return RedirectToAction("Index");
        }
    }
}
