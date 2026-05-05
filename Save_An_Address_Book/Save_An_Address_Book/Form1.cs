using System.Xml.Linq;

namespace Save_An_Address_Book
{
    public partial class Form1 : Form
    {
        private const string FilePath = "contactsSravani.txt";


        public Form1()
        {
            InitializeComponent();

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Contacts Contact = new Contacts(textBoxName.Text, textBoxPostalAddress.Text,
                               int.Parse(textBoxPostalCode.Text), textBoxPostalAddress.Text,
                               int.Parse(textBoxTelePhone.Text), textBoxEmail.Text);

            saveContact(Contact);
        }
        private void saveContact(Contacts contactLocal)
        {
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
            }
            using (var writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine($"{contactLocal.Name},{contactLocal.StreetAddress}," +
                                 $"{contactLocal.PostalCode},{contactLocal.PostalAddress}," +
                                 $"{contactLocal.TelePhone},{contactLocal.Email}");
            }

            MessageBox.Show("Contact saved successfully.");


        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            UpdateContact(textBoxName.Text, textBoxStreetAddress.Text,
                           int.Parse(textBoxPostalCode.Text), textBoxPostalAddress.Text,
                           int.Parse(textBoxTelePhone.Text), textBoxEmail.Text);

        }
        private void UpdateContact(string contactName, string streetAddress,
                                   int contactPostalCode, string contactPostalAddress,
                                   int telePhone, string email)
        {
            if ((!File.Exists(FilePath)))
            {
                File.Create(FilePath).Close();
            }

            var lines = File.ReadAllLines(FilePath);

            List<Contacts> contacts = new List<Contacts>();

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                Contacts lineContact = new Contacts(parts[0], parts[1], int.Parse(parts[2]), parts[3],
                                                   int.Parse(parts[4]), parts[5]);
                contacts.Add(lineContact);
            }
            contacts.ForEach(person =>
            {
                if (person.Name == contactName)
                {

                    person.StreetAddress = streetAddress;
                    person.PostalCode = contactPostalCode;
                    person.PostalAddress = contactPostalAddress;
                    person.TelePhone = telePhone;
                    person.Email = email;

                }

            });
            var updatedLines = contacts.Select(contact => $"{contact.Name},{contact.StreetAddress}," +
                                                          $"{contact.PostalCode},{contact.PostalAddress}," +
                                                          $"{contact.TelePhone},{contact.Email}").ToList();

            File.WriteAllLines(FilePath, updatedLines);
            MessageBox.Show("Contact updated successfully.");


        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Deletecontact(textBoxName.Text);


        }
        private void Deletecontact(string name)
        {
            var lines = File.ReadAllLines(FilePath);

            List<Contacts> contacts = new List<Contacts>();
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                Contacts lineContact = new Contacts(parts[0], parts[1], int.Parse(parts[2]), parts[3],
                                                   int.Parse(parts[4]), parts[5]);
                if (name != parts[0])
                {
                    contacts.Add(lineContact);
                }


            }
            var NewLines = contacts.Select(contact => $"{contact.Name},{contact.StreetAddress}," +
                                                          $"{contact.PostalCode},{contact.PostalAddress}," +
                                                          $"{contact.TelePhone},{contact.Email}").ToList();

            File.WriteAllLines(FilePath, NewLines);
            MessageBox.Show("Contact deleted successfully.");
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            SearchByName(textBoxName.Text);

        }
        private void SearchByName(string Name)
        {
            var lines = File.ReadAllLines(FilePath);
            List<Contacts> contacts = new List<Contacts>();
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                Contacts lineContact = new Contacts(parts[0], parts[1], int.Parse(parts[2]), parts[3],
                                                   int.Parse(parts[4]), parts[5]);
                if (parts[0].Contains(Name))
                {
                    contacts.Add(lineContact);
                }

            }
            listBoxContacts.DataSource = contacts;
            listBoxContacts.DisplayMember = "Name";

        }

        private void listBoxContacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            Contacts selectedcontacts = listBoxContacts.SelectedItem as Contacts;
            if (selectedcontacts != null)
            {
                textBoxName.Text = selectedcontacts.Name;
                textBoxStreetAddress.Text = selectedcontacts.StreetAddress;
                textBoxPostalCode.Text = selectedcontacts.PostalCode.ToString();
                textBoxPostalAddress.Text = selectedcontacts.PostalAddress;
                textBoxTelePhone.Text = selectedcontacts.TelePhone.ToString();
                textBoxEmail.Text = selectedcontacts.Email;
                
            }
        }
    }
}
