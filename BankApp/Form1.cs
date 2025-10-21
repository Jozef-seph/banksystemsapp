namespace BankApp
{
    /// <summary>
    /// This is the main banking form that handles all the primary banking operations
    /// It shows account information and lets users perform transactions
    /// </summary>
    public partial class BankApp : Form
    {
        // Constructor - This runs when the form is created
        public BankApp()
        {
            InitializeComponent();
        }

        // Closes the entire application when the Close button is clicked
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // This runs when the form first loads
        private void BankApp_Load(object sender, EventArgs e)
        {
            // Set the scrollbar to show the current user's account
            vScrollBar1.Value = Program.intCurrentUser;

            // Update the display with current user's information
            updateClient();

            // Set up the columns in our transaction history list
            listView1.Columns.Add("ID", 165);        // Transaction ID
            listView1.Columns.Add("From", 150);      // Sender
            listView1.Columns.Add("To", 150);        // Receiver
            listView1.Columns.Add("Money", 150);     // Amount
            listView1.Columns.Add("Time", 190);      // Time of transaction
        }

        // Opens the password change form
        private void btnPassword_Click(object sender, EventArgs e)
        {
            this.Hide();                         // Hide the main form
            frmPassword fmPass = new frmPassword();
            fmPass.Show();                       // Show password change form
        }

        // Handles the Deposit button click
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTrans fmTran = new frmTrans("Deposit", 3); // Create deposit form (type 3)
            fmTran.ShowDialog();                                 // Show the deposit form
            this.Show();
            updateClient();
        }

        // Updates display when user scrolls through different accounts
        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            Program.intCurrentUser = vScrollBar1.Value;    // Update selected user
            updateClient();                                // Refresh display
        }

        // Updates all the information shown on the form for the current account
        private void updateClient()
        {
            // Update user's profile picture
            pictureBox1.Image = imageList1.Images[Program.intCurrentUser];

            // Update account information
            lblID.Text = Program.bankAccs[Program.intCurrentUser].ID;         // Account ID
            lblName.Text = Program.bankAccs[Program.intCurrentUser].Name;     // Account holder name
            txtBalance.Text = Program.bankAccs[Program.intCurrentUser].Balance.ToString(); // Current balance
            RefreshTransactionList();
        }

        // Handles the Transfer button click
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTrans fmTran = new frmTrans("Transfer money to", 1); // Create transfer form (type 1)
            fmTran.ShowDialog();                                          // Show the transfer form
            this.Show();
            updateClient();
        }

        // Handles the Withdraw button click
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTrans fmTran = new frmTrans("Withdraw", 2); // Create withdraw form (type 2)
            fmTran.ShowDialog();                                 // Show the withdraw form
            this.Show();
            updateClient();
        }

        // Updates information whenever the form becomes active
        private void BankApp_Activated(object sender, EventArgs e)
        {
            updateClient(); // Refresh display with current information
        }

        /// <summary>
        /// Adds a new transaction to the transaction history list
        /// </summary>
        /// <param name="col1">Transaction ID</param>
        /// <param name="col2">From Account</param>
        /// <param name="col3">To Account</param>
        /// <param name="col4">Amount</param>
        /// <param name="col5">Time</param>
        public void updateListView(string col1, string col2, string col3, string col4, string col5)
        {
            try
            {
                // Create a new row for the transaction
                ListViewItem row = new ListViewItem(col1);     // First column (ID)
                row.SubItems.Add(col2);                        // Second column (From)
                row.SubItems.Add(col3);                        // Third column (To)
                row.SubItems.Add(col4);                        // Fourth column (Amount)
                row.SubItems.Add(col5);                        // Fifth column (Time)

                // Add the new transaction to the list
                listView1.Items.Add(row);
                // Ensure the newest item is visible
                row.EnsureVisible();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating transaction list: " + ex.Message, "Error");
            }
        }

        private void RefreshTransactionList()
        {
            try
            {
                // Don't clear the transaction list - keep existing transactions
                // The transactions are added via updateListView when they occur
                // This method can be used for future enhancements like loading from database
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing transactions: " + ex.Message, "Error");
            }
        }

        // Handles actions when the form is closing
        private void BankApp_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Add any cleanup code here if needed
        }

        // Closes the application when the form is closed
        private void BankApp_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        // Handles selection changes in the transaction history list
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Add code here if you want to do something when a transaction is selected
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            // Not needed unless you want to add specific behavior
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
