using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_Layer
{
    public partial class Customer
    {
        private int CustID;
        private string CustName;
        private string CustEmail;
        private string CustPhone;
        private string CustIsActive;
        public int CustomerID
        {
            get
            {
                return CustID;
            }
            set
            {
                CustID = value;
            }
        }

        public string CustomerName
        {
            get
            {
                return CustName;
            }
            set
            {
                CustName = value;
            }
        }

        public string CustomerEmail
        {
            get
            {
                return CustEmail;
            }
            set
            {
                CustEmail = value;
            }
        }
        public string CustomerPhone
        {
            get
            {
                return CustPhone.ToString();
            }
            set
            {
                CustPhone = value;
            }
        }
        public string IsActive
        {
            get
            {
                return CustIsActive;
            }
            set
            {
                CustIsActive = value;
            }
        }

        public Customer(int CustID, string CustName, string CustEmail, string CustPhone, string CustIsActive)
        {

            CustomerID = CustID;
            CustomerName = CustName;
            CustomerEmail = CustEmail;
            CustomerPhone = CustPhone;
            IsActive = CustIsActive;

        }
    }
}
