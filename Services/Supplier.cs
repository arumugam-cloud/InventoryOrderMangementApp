public partial class Supplier
{
    private string SupID;
    private string SupName;
    private string ContEmail;
    private bool Suppisact;
    public string SuppID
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
    public bool IsActive
    {
        get
        {
            return Suppisact;
        }
        set
        {
            Suppisact = value;
        }
    }

    public Supplier(string SupID, string SupName, string ContEmail,bool Suppisact)
    {
        SuppID = SupID;
        SupplierName = SupName;
        ContactEmail = ContEmail;
        IsActive = Suppisact;
    }

    public Supplier()
    {
    }
}