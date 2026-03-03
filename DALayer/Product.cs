using System;
using System.Collections.Generic;
using System.Text;

namespace DAL_Layer
{
        public partial class Product
        {
            private int ProdId;
            private string Prodname;
            private string Prodsku;
            private decimal ProdUP;
            private int Prodqoh;
            private int Prodrol;
            private int ProdSupid;

            public int ProductID
            {
                get
                {
                    return ProdId;
                }
                set
                {
                    ProdId = value;
                }
            }

            public string ProName
            {
                get
                {
                    return Prodname;
                }
                set
                {
                    Prodname = value;
                }
            }

            public string SKU
            {
                get
                {
                    return Prodsku;
                }
                set
                {
                    Prodsku = value;
                }
            }

            public decimal UnitPrice
            {
                get
                {
                    return ProdUP;
                }
                set
                {
                    ProdUP = value;
                }
            }

            public int QuantityOnHand
            {
                get
                {
                    return Prodqoh;
                }
                set
                {
                    Prodqoh = value;
                }
            }

            public int ReOrderLevel
            {
                get
                {
                    return Prodrol;
                }
                set
                {
                    Prodrol = value;
                }
            }

            public int SupplierID
            {
                get
                {
                    return ProdSupid;
                }
                set
                {
                    ProdSupid = value;
                }
            }

            public Product(int ProdID, string ProdName, string ProdSKU, decimal ProdUP, int ProdQOH, int ProdROL, int ProdSupID)
            {
                ProductID = ProdID;
                ProName = ProdName;
                SKU = ProdSKU;
                UnitPrice = ProdUP;
                QuantityOnHand = ProdQOH;
                ReOrderLevel = ProdROL;
                SupplierID = ProdSupID;
            }

            public Product()
            {
            }
        }
    }


