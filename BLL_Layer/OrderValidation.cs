using DAL_Layer;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL_Layer
{
    public class OrderValidation
    {
        public static bool OrdValidation(Order order, string btnClick)
        {
            bool ZeroCheck, Result;

            if (String.IsNullOrEmpty(order.OrdDate) || String.IsNullOrEmpty(order.OrdStatus) || (order.TotalAmt == null)||(order.CustID==null))
            {
                throw new Exception("Provide Values for Order Date, Status, CustomerID, CustomerName and TotalAmount");
            }
            else
            {
                ZeroCheck = true;
            }

            if (ZeroCheck == true & btnClick == "Save")
            {
                Result = OrderRepo.SaveOrder(order);
            }
            else
            {
                Result = false;
            }
            return Result;
        }

    }
}

   