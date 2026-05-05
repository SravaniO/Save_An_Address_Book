using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Save_An_Address_Book
{
    public class Contacts
    {
        public string Name { get; set; }
        public string StreetAddress { get; set; }
        public int PostalCode { get; set; }
        public string PostalAddress { get; set; }
        public int TelePhone { get; set; }
        public string Email { get; set; }

        public Contacts(string name, string streetAddress, 
                        int postalCode, string postalAddress, 
                        int telePhone, string email)
        {
            Name = name;
            StreetAddress = streetAddress;
            PostalCode = postalCode;
            PostalAddress = postalAddress;
            TelePhone = telePhone;
            Email = email;
        }
    }
}
