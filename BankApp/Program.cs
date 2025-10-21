namespace BankApp
{
    internal static class Program
    {
        /// <summary>
        /// This is where our banking application starts and sets up everything we need
        /// </summary>
        /// STUDENT NAME AND ID
        /// Jaskaran Singh - A00165198
        /// Joseph Kambo - A00157248
        /// Vishal Narendrakumar Patel - A00180807

        // Utility class that provides helper methods for our application
        public static Ultility toolObj = new Ultility();

        // Main form of our banking application that users will see
        public static BankApp fmBank = new BankApp();

        // Login form that appears when the application starts
        public static frmLogin fmLog = new frmLogin();

        // Store the username of the person who logged in
        public static string userName = "";

        // Store the encrypted (hashed) password for security
        public static string hashPassWord = "";

        // Array to store all our bank accounts - we're creating space for 5 accounts
        public static BankAcc[] bankAccs = new BankAcc[5];

        // Keeps track of which user/account we're currently looking at (0 to 4)
        public static int intCurrentUser = 0;

        [STAThread]
        static void Main()
        {
            // This sets up Windows Forms for our application
            ApplicationConfiguration.Initialize();

            // Create 5 sample bank accounts with initial data
            // Each account gets:
            // - A unique ID (created by toolObj.SetID())
            // - A name
            // - An initial balance amount
            bankAccs[0] = new BankAcc(toolObj.SetID(), "Alice Mark", 250000);
            bankAccs[1] = new BankAcc(toolObj.SetID(), "Bob King", 607000);
            bankAccs[2] = new BankAcc(toolObj.SetID(), "Charlie Brown", 478993);
            bankAccs[3] = new BankAcc(toolObj.SetID(), "Clara Mayor", 83672);
            bankAccs[4] = new BankAcc(toolObj.SetID(), "David John", 231987);

            // Start the application by showing the login form
            // The user must log in before they can see the main banking form
            Application.Run(fmLog);
        }
    }
}