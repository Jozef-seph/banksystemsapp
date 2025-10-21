namespace BankApp
{
    public partial class frmTrans : Form
    {
        private int tranType;
        private int toClient;
        private Label lblReceiver; // Created in code

        public frmTrans(string frmName, int intType)
        {
            InitializeComponent();

            // Create lblReceiver if not in designer
            lblReceiver = new Label
            {
                Name = "lblReceiver",
                Text = "Receiver:",
                AutoSize = true,
                Location = new System.Drawing.Point(20, 60), // Adjust as needed
                Visible = false
            };
            this.Controls.Add(lblReceiver);

            tranType = intType;
            this.Text = frmName;

            // Default to current user
            toClient = Program.intCurrentUser;

            // Setup scrollbar limits safely
            vScrollBar1.Minimum = 0;
            vScrollBar1.Maximum = Program.bankAccs.Length - 1;
            vScrollBar1.Value = toClient;

            // Adjust form controls based on transaction type
            switch (tranType)
            {
                case 1: // Transfer
                    vScrollBar1.Visible = true;
                    lblReceiver.Visible = true;
                    txtName.Visible = true;
                    break;
                case 2: // Withdraw
                case 3: // Deposit
                    vScrollBar1.Visible = false;
                    lblReceiver.Visible = false;
                    txtName.Visible = false;
                    break;
            }
        }

        private void frmTrans_Load(object sender, EventArgs e)
        {
            UpdateClientDisplay();
        }

        private void UpdateClientDisplay()
        {
            if (toClient >= 0 && toClient < Program.bankAccs.Length)
            {
                txtID.Text = Program.bankAccs[toClient].ID;
                txtName.Text = Program.bankAccs[toClient].Name;
            }
        }

        private string GetLastTwoDigitsID()
        {
            var id = Program.bankAccs[Program.intCurrentUser].ID;
            return id.Length >= 2 ? id[^2..] : id;
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            toClient = vScrollBar1.Value;
            UpdateClientDisplay();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            if (!decimal.TryParse(txtMoney.Text.Trim(), out decimal decMoney) || decMoney <= 0)
            {
                MessageBox.Show("Please enter a valid amount greater than zero.", "Invalid Amount");
                txtMoney.Focus();
                return;
            }

            bool transactionSucceeded = false;

            switch (tranType)
            {
                case 1: // Transfer
                    if (Program.intCurrentUser == toClient)
                    {
                        MessageBox.Show("Cannot transfer to the same account.", "Invalid Transfer");
                        return;
                    }

                    if (Program.bankAccs[Program.intCurrentUser].Balance < decMoney)
                    {
                        MessageBox.Show("Insufficient funds for this transfer.", "Transfer Failed");
                        return;
                    }

                    transactionSucceeded = Program.bankAccs[Program.intCurrentUser].Withdraw(decMoney) &&
                                           Program.bankAccs[toClient].Deposit(decMoney);

                    if (transactionSucceeded)
                    {
                        Program.fmBank.updateListView(
                            "T" + GetLastTwoDigitsID() + "-" + Program.toolObj.TransID(),
                            Program.bankAccs[Program.intCurrentUser].ID,
                            Program.bankAccs[toClient].ID,
                            decMoney.ToString("N2"),
                            now.ToString("HH:mm:ss")
                        );
                    }
                    break;

                case 2: // Withdraw
                    transactionSucceeded = Program.bankAccs[Program.intCurrentUser].Withdraw(decMoney);
                    if (transactionSucceeded)
                    {
                        Program.fmBank.updateListView(
                            "W" + GetLastTwoDigitsID() + "-" + Program.toolObj.TransID(),
                            Program.bankAccs[Program.intCurrentUser].ID,
                            "",
                            "-" + decMoney.ToString("N2"),
                            now.ToString("HH:mm:ss")
                        );
                    }
                    break;

                case 3: // Deposit
                    transactionSucceeded = Program.bankAccs[Program.intCurrentUser].Deposit(decMoney);
                    if (transactionSucceeded)
                    {
                        Program.fmBank.updateListView(
                            "D" + GetLastTwoDigitsID() + "-" + Program.toolObj.TransID(),
                            "",
                            Program.bankAccs[Program.intCurrentUser].ID,
                            "+" + decMoney.ToString("N2"),
                            now.ToString("HH:mm:ss")
                        );
                    }
                    break;
            }

            if (transactionSucceeded)
            {
                MessageBox.Show("Transaction completed successfully!", "Success");
                this.Close();
            }
            else
            {
                MessageBox.Show("Transaction failed. Please try again.", "Error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
