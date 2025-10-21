namespace BankApp
{
    partial class BankApp
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BankApp));
            lblName = new Label();
            btnTransfer = new Button();
            groupBox3 = new GroupBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            lblID = new Label();
            vScrollBar1 = new VScrollBar();
            pictureBox1 = new PictureBox();
            btnWithdraw = new Button();
            btnDeposit = new Button();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            txtBalance = new TextBox();
            btnClose = new Button();
            imageList1 = new ImageList(components);
            groupBox2 = new GroupBox();
            listView1 = new ListView();
            btnPassword = new Button();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Black", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.Blue;
            lblName.Location = new Point(26, 175);
            lblName.Margin = new Padding(2, 0, 2, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(202, 45);
            lblName.TabIndex = 3;
            lblName.Text = "David John";
            lblName.Click += lblName_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = SystemColors.InactiveCaption;
            btnTransfer.Font = new Font("Microsoft Sans Serif", 7.875F, FontStyle.Bold);
            btnTransfer.Location = new Point(52, 133);
            btnTransfer.Margin = new Padding(2);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(157, 66);
            btnTransfer.TabIndex = 2;
            btnTransfer.Text = "&Transfer";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox2);
            groupBox3.Controls.Add(label1);
            groupBox3.Controls.Add(lblID);
            groupBox3.Controls.Add(vScrollBar1);
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(lblName);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Margin = new Padding(2);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(2);
            groupBox3.Size = new Size(944, 312);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Use ScrollBar to select client";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.Location = new Point(235, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(707, 312);
            pictureBox2.TabIndex = 15;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(392, 7);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 14;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 7.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblID.Location = new Point(36, 143);
            lblID.Margin = new Padding(2, 0, 2, 0);
            lblID.Name = "lblID";
            lblID.Size = new Size(0, 21);
            lblID.TabIndex = 7;
            // 
            // vScrollBar1
            // 
            vScrollBar1.Dock = DockStyle.Left;
            vScrollBar1.LargeChange = 1;
            vScrollBar1.Location = new Point(2, 26);
            vScrollBar1.Maximum = 4;
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(28, 284);
            vScrollBar1.TabIndex = 1;
            vScrollBar1.Scroll += vScrollBar1_Scroll;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(40, 26);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 117);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = SystemColors.InactiveCaption;
            btnWithdraw.Font = new Font("Microsoft Sans Serif", 7.875F, FontStyle.Bold);
            btnWithdraw.Location = new Point(392, 133);
            btnWithdraw.Margin = new Padding(2);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(157, 66);
            btnWithdraw.TabIndex = 3;
            btnWithdraw.Text = "&Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = SystemColors.InactiveCaption;
            btnDeposit.Font = new Font("Microsoft Sans Serif", 7.875F, FontStyle.Bold);
            btnDeposit.Location = new Point(726, 133);
            btnDeposit.Margin = new Padding(2);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(157, 66);
            btnDeposit.TabIndex = 4;
            btnDeposit.Text = "&Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel1);
            groupBox1.Controls.Add(btnTransfer);
            groupBox1.Controls.Add(btnDeposit);
            groupBox1.Controls.Add(btnWithdraw);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 312);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(944, 216);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Balance";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(txtBalance);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(2, 26);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(940, 84);
            panel1.TabIndex = 11;
            // 
            // txtBalance
            // 
            txtBalance.BackColor = Color.White;
            txtBalance.Dock = DockStyle.Fill;
            txtBalance.Font = new Font("Segoe UI", 28.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBalance.ForeColor = Color.Navy;
            txtBalance.Location = new Point(0, 0);
            txtBalance.Margin = new Padding(2);
            txtBalance.Name = "txtBalance";
            txtBalance.ReadOnly = true;
            txtBalance.Size = new Size(940, 82);
            txtBalance.TabIndex = 0;
            txtBalance.TabStop = false;
            txtBalance.Text = "250000";
            txtBalance.TextAlign = HorizontalAlignment.Center;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(460, 854);
            btnClose.Margin = new Padding(2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(157, 66);
            btnClose.TabIndex = 6;
            btnClose.Text = "&Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "m1.jpg");
            imageList1.Images.SetKeyName(1, "m2.jpg");
            imageList1.Images.SetKeyName(2, "m3.jpg");
            imageList1.Images.SetKeyName(3, "m4.png");
            imageList1.Images.SetKeyName(4, "m5.png");
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(listView1);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 528);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(944, 445);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Transactions";
            // 
            // listView1
            // 
            listView1.BorderStyle = BorderStyle.FixedSingle;
            listView1.Dock = DockStyle.Fill;
            listView1.GridLines = true;
            listView1.Location = new Point(2, 26);
            listView1.Margin = new Padding(2);
            listView1.Name = "listView1";
            listView1.Size = new Size(940, 417);
            listView1.TabIndex = 0;
            listView1.TabStop = false;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // btnPassword
            // 
            btnPassword.Location = new Point(244, 854);
            btnPassword.Margin = new Padding(2);
            btnPassword.Name = "btnPassword";
            btnPassword.Size = new Size(157, 66);
            btnPassword.TabIndex = 5;
            btnPassword.Text = "&Password";
            btnPassword.UseVisualStyleBackColor = true;
            btnPassword.Click += btnPassword_Click;
            // 
            // BankApp
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(944, 820);
            Controls.Add(btnPassword);
            Controls.Add(groupBox2);
            Controls.Add(btnClose);
            Controls.Add(groupBox1);
            Controls.Add(groupBox3);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BankApp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NSW Bank - ISE102 branch";
            Activated += BankApp_Activated;
            FormClosing += BankApp_FormClosing;
            FormClosed += BankApp_FormClosed;
            Load += BankApp_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label lblName;
        private Button btnTransfer;
        private GroupBox groupBox3;
        private Button btnWithdraw;
        private Button btnDeposit;
        private GroupBox groupBox1;
        private Panel panel1;
        private TextBox txtBalance;
        private Button btnClose;
        private PictureBox pictureBox1;
        private ImageList imageList1;
        private GroupBox groupBox2;
        private ListView listView1;
        private Button btnPassword;
        private VScrollBar vScrollBar1;
        private Label lblID;
        private Label label1;
        private PictureBox pictureBox2;
    }
}
