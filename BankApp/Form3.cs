namespace BankApp
{
    // This form is the login screen for the banking application
    public partial class frmLogin : Form
    {
        // Default User Name and Password for testing:
        // Name: tua
        // Pass: Ise102@1004
        // Hash: ea22261ddb8bcab6b21bcaefe3fa4c1367668ccff063c9f05106484773ef153e

        // Constructor - runs when the login form is created
        public frmLogin()
        {
            InitializeComponent();
        }

        // This method runs when the Close button is clicked
        // It closes the entire application
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // This method runs when the Login button is clicked
        // It checks if the username and password are correct
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Hash the password entered by the user for security
            string hashPass = Program.toolObj.CreateHash(mskUPass.Text);

            // Read the stored username and hashed password from a file
            string data = Program.toolObj.ReadFromFile("bkPass.txt");

            // The file stores username and password separated by #
            string[] logParams = data.Split('#');

            // Save the username and hashed password to global variables
            Program.userName = logParams[0];
            Program.hashPassWord = logParams[1];

            // Check if the entered username and password match the stored ones
            if ((txtUName.Text == Program.userName) & (hashPass == Program.hashPassWord))
            {
                // If correct, show the main banking form and hide the login form
                Program.fmBank.Show();
                this.Hide();
            }
            else
            {
                // If incorrect, show an error message
                MessageBox.Show("Invalid user ID or password!", "Login failed");
            }
        }

        // This method runs when the login form is closed
        // It closes the entire application
        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // This method runs when the login form loads
        // You can add code here to set up the form if needed
        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        // This method runs when label3 is clicked
        // Not used for now, but you can add code here if needed
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
