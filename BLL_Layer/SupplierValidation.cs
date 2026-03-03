
using DAL_Layer;

namespace BLL_Layer
{
    public class SupplierValidation
    {
        public static bool SuppValidation(Supplier supplier, string btnClick)
        {
            bool ZeroCheck, Result;

            if (String.IsNullOrEmpty(supplier.SupplierName) || String.IsNullOrEmpty(supplier.ContactEmail) || (supplier.ContNo == null ))
            {
                throw new Exception("Provide Values for Supplier Name, Number and Email");
            }
            else
            {
                ZeroCheck = true;
            }

            if (ZeroCheck == true & btnClick == "Save")
            {
                Result = SupplierRepo.SaveSupplier(supplier);
            }
            //else if (ZeroCheck == true & btnClick == "Update")
            //{
            //    Result = SupplierRepo.UpdateSupplier(supplier);
            //}
            //else if (ZeroCheck == true & btnClick == "Delete")
            //{
            //    Result = SupplierRepo.DeleteSupplier(supplier.SuppID);
            //}
            else
            {
                Result = false;
            }
            return Result;
        }
        //public bool CheckAvailability(int SupplierID)
        //{
        //    List<Supplier> supplier;
        //    var result = default(bool);
        //    try
        //    {
        //        if (SupplierID == null)
        //        {
        //            supplier = SupplierRepo.GetSupplierDetails(SupplierID);
        //            if (supplier.Count > 0)
        //            {
        //                result = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error Displaying Product" + ex.Message);
        //    }
        //    return result;
        //}

    }
}
