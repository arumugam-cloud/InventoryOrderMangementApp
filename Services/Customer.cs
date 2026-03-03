using System.Collections.Generic;
public partial class Customer
{
    private string CustID;
    private string CustName;
    private string CustEmail;
    private int CustPhone;
    private bool CustIsActive;
    public string CustomerID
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
            CustPhone = Convert.ToInt32(value);
        }
    }
    public bool IsActive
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

    public Customer(string CustID, string CustName, string CustEmail, string CustPhone, bool IsActive)
    {

        CustomerID = CustID;
        CustomerName = CustName;
        CustomerEmail = CustEmail;
        CustomerPhone = CustPhone;
        IsActive = CustIsActive;

    }
}