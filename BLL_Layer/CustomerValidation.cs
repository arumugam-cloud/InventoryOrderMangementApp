using DAL_Layer;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL_Layer
{
    public class CustomerValidation
    {
        public static bool CustValidation(Customer customer, string btnClick)
        {
            bool ZeroCheck, Result;

            if (String.IsNullOrEmpty(customer.CustomerName) || String.IsNullOrEmpty(customer.CustomerEmail) || String.IsNullOrEmpty(customer.CustomerPhone))
            {
                throw new Exception("Provide Values for Customer Name, PhoneNumber and Email");
            }
            else
            {
                ZeroCheck = true;
            }

            if (ZeroCheck == true & btnClick == "Save")
            {
                Result = CustomerRepo.SaveCustomer(customer);
            }
            else
            {
                Result = false;
            }
            return Result;
        }

    }
}

    
