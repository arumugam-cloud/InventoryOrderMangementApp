using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_Layer
{
    public partial class Supplier
    {
        private int SupID;
        private string SupName;
        private string ContEmail;
        private int ContactNo;
        public int SuppID
        {
            get
            {
                return SupID;
            }
            set
            {
                SupID = value;
            }
        }

        public int ContNo
        {
            get
            {
                return ContactNo;
            }
            set
            {
                ContactNo = value;
            }
        }

        public string SupplierName
        {
            get
            {
                return SupName;
            }
            set
            {
                SupName = value;
            }
        }
        public string ContactEmail
        {
            get
            {
                return ContEmail;
            }
            set
            {
                ContEmail = value;
            }
        }
        public Supplier(int SupID, string SupName, int ContNo, string ContEmail)
        {
            SuppID = SupID;
            SupplierName = SupName;
            ContactNo = ContNo;
            ContactEmail = ContEmail;
        }

        public Supplier()
        {
        }
    }
}
