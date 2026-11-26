namespace itiSession
{
    public partial class Customer
    {
        public string Email { get; set; }
        public String Address { get; set; }

        public override string ToString()
        {
            return "Id\t:" + Id +
                   "\nName\t: " + Name +
                   "\nEmail\t: " + Email +
                   "\nAdress\t: " + Address;
        }
    }


}

