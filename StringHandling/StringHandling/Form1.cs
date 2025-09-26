namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void btnParse_Click(object sender, EventArgs e)
        {
            string emailAddress = txtEmail.Text;
            int atIndex = emailAddress.IndexOf('@');
            if (atIndex > -1)
            {
                string userName = emailAddress.Substring(0, atIndex);
                string domainName = emailAddress.Substring(atIndex + 1);
                MessageBox.Show(Text = $"User name: {userName}\nDomain name: {domainName}", "Email Address Parsed");

            }
        }

        private void btnFormat_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text;
            int cityLastIndex = city.Length;
            string state = txtState.Text;
            int stateLastIndex = state.Length;
            string zip = txtZipCode.Text;

            string formattedAddress = city.Insert(cityLastIndex, ", ") + state.ToUpper() + " " + zip;
            MessageBox.Show(formattedAddress, "Formatted Address");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}