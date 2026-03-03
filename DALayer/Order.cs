using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_Layer
{
    public class Order
    {
        private int OrderID;
        private string OrderDate;
        private string OrderStatus;
        private int TotalAmount;
        private int CustomerID;
        
        public int OrdID
        {
            get
            {
                return OrderID;
            }
            set
            {
               OrderID = value;
            }
        }

        public string OrdDate
        {
            get
            {
                return OrderDate;
            }
            set
            {
                OrderDate = value;
            }
        }

        public string OrdStatus
        {
            get
            {
                return OrderStatus;
            }
            set
            {
                OrderStatus = value;
            }
        }
        public int TotalAmt
        {
            get
            {
                return TotalAmount;
            }
            set
            {
                TotalAmount = value;
            }
        }
        public int CustID
        {
            get
            {
                return CustomerID;
            }
            set
            {
                CustomerID = value;
            }
        }
        public Order(int OrderID, string OrderDate,int TotalAmount, int CustID, string OrderStatus)
        {
            OrdID = OrderID;
            OrdDate = OrderDate;
            TotalAmt = TotalAmount;
            CustID = CustomerID;
            OrdStatus = OrderStatus;
        }

    }
}


