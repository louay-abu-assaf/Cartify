namespace Online_Store.UserControls
{
    partial class ctrOrderCard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            pnlStatus = new Guna.UI2.WinForms.Guna2Panel();
            lblStatus = new Label();
            lblCount = new Label();
            lblAddress = new Label();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            btnExpand = new Guna.UI2.WinForms.Guna2Button();
            pictureBox1 = new PictureBox();
            lblSubPrice = new Label();
            lblOrderDate = new Label();
            lblOrderID = new Label();
            pnlDetails = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            dgvOrdersData = new Guna.UI2.WinForms.Guna2DataGridView();
            lblTotal = new Label();
            pnlHeader.SuspendLayout();
            pnlStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlDetails.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrdersData).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlStatus);
            pnlHeader.Controls.Add(lblCount);
            pnlHeader.Controls.Add(lblAddress);
            pnlHeader.Controls.Add(guna2Button1);
            pnlHeader.Controls.Add(btnExpand);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(lblSubPrice);
            pnlHeader.Controls.Add(lblOrderDate);
            pnlHeader.Controls.Add(lblOrderID);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1254, 119);
            pnlHeader.TabIndex = 0;
            // 
            // pnlStatus
            // 
            pnlStatus.BorderColor = Color.Red;
            pnlStatus.BorderRadius = 15;
            pnlStatus.BorderThickness = 3;
            pnlStatus.Controls.Add(lblStatus);
            pnlStatus.CustomizableEdges = customizableEdges1;
            pnlStatus.Location = new Point(678, 8);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlStatus.Size = new Size(141, 38);
            pnlStatus.TabIndex = 35;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Iskoola Pota", 10.2F, FontStyle.Bold);
            lblStatus.Location = new Point(21, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(100, 19);
            lblStatus.TabIndex = 36;
            lblStatus.Text = "● Delivered";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.BackColor = Color.Transparent;
            lblCount.Font = new Font("Iskoola Pota", 10.2F, FontStyle.Bold);
            lblCount.Location = new Point(398, 26);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(58, 19);
            lblCount.TabIndex = 34;
            lblCount.Text = "Count";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Iskoola Pota", 10.2F, FontStyle.Bold);
            lblAddress.Location = new Point(328, 80);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(72, 19);
            lblAddress.TabIndex = 33;
            lblAddress.Text = "Address";
            // 
            // guna2Button1
            // 
            guna2Button1.BorderColor = Color.FromArgb(254, 121, 18);
            guna2Button1.BorderRadius = 10;
            guna2Button1.BorderThickness = 2;
            guna2Button1.CustomizableEdges = customizableEdges3;
            guna2Button1.DisabledState.BorderColor = Color.DarkGray;
            guna2Button1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2Button1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2Button1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2Button1.FillColor = Color.FromArgb(254, 120, 18);
            guna2Button1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.Black;
            guna2Button1.Location = new Point(1090, 60);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Button1.Size = new Size(138, 44);
            guna2Button1.TabIndex = 32;
            guna2Button1.Text = "View Details";
            // 
            // btnExpand
            // 
            btnExpand.CustomizableEdges = customizableEdges5;
            btnExpand.DisabledState.BorderColor = Color.DarkGray;
            btnExpand.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExpand.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExpand.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExpand.FillColor = Color.Transparent;
            btnExpand.Font = new Font("Segoe UI", 9F);
            btnExpand.ForeColor = Color.White;
            btnExpand.Image = Properties.Resources.icons8_expand_500;
            btnExpand.ImageSize = new Size(30, 30);
            btnExpand.Location = new Point(1196, 8);
            btnExpand.Name = "btnExpand";
            btnExpand.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnExpand.Size = new Size(44, 38);
            btnExpand.TabIndex = 31;
            btnExpand.Click += btnExpand_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(254, 233, 214);
            pictureBox1.Image = Properties.Resources.icons8_box_500;
            pictureBox1.Location = new Point(28, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // lblSubPrice
            // 
            lblSubPrice.AutoSize = true;
            lblSubPrice.BackColor = Color.Transparent;
            lblSubPrice.Font = new Font("Iskoola Pota", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubPrice.Location = new Point(678, 75);
            lblSubPrice.Name = "lblSubPrice";
            lblSubPrice.Size = new Size(107, 24);
            lblSubPrice.TabIndex = 29;
            lblSubPrice.Text = "SubPrice : ";
            // 
            // lblOrderDate
            // 
            lblOrderDate.AutoSize = true;
            lblOrderDate.BackColor = Color.Transparent;
            lblOrderDate.Font = new Font("Iskoola Pota", 10.2F, FontStyle.Bold);
            lblOrderDate.Location = new Point(154, 80);
            lblOrderDate.Name = "lblOrderDate";
            lblOrderDate.Size = new Size(106, 19);
            lblOrderDate.TabIndex = 28;
            lblOrderDate.Text = "OrderDate : ";
            // 
            // lblOrderID
            // 
            lblOrderID.AutoSize = true;
            lblOrderID.BackColor = Color.Transparent;
            lblOrderID.Font = new Font("Iskoola Pota", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderID.Location = new Point(154, 22);
            lblOrderID.Name = "lblOrderID";
            lblOrderID.Size = new Size(99, 24);
            lblOrderID.TabIndex = 27;
            lblOrderID.Text = "Order ID:";
            // 
            // pnlDetails
            // 
            pnlDetails.BackColor = Color.White;
            pnlDetails.Controls.Add(label1);
            pnlDetails.Controls.Add(panel1);
            pnlDetails.Controls.Add(lblTotal);
            pnlDetails.Location = new Point(0, 125);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(1254, 299);
            pnlDetails.TabIndex = 1;
            pnlDetails.Paint += pnlDetails_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Iskoola Pota", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(861, 253);
            label1.Name = "label1";
            label1.Size = new Size(120, 24);
            label1.TabIndex = 36;
            label1.Text = "Total Price :";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvOrdersData);
            panel1.Location = new Point(0, -7);
            panel1.Name = "panel1";
            panel1.Size = new Size(1254, 239);
            panel1.TabIndex = 33;
            // 
            // dgvOrdersData
            // 
            dgvOrdersData.AllowUserToAddRows = false;
            dgvOrdersData.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvOrdersData.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvOrdersData.BackgroundColor = Color.FromArgb(254, 248, 245);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(253, 248, 244);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(250, 120, 20);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvOrdersData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvOrdersData.ColumnHeadersHeight = 32;
            dgvOrdersData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvOrdersData.DefaultCellStyle = dataGridViewCellStyle3;
            dgvOrdersData.GridColor = Color.FromArgb(238, 238, 239);
            dgvOrdersData.Location = new Point(3, 0);
            dgvOrdersData.Name = "dgvOrdersData";
            dgvOrdersData.ReadOnly = true;
            dgvOrdersData.RowHeadersVisible = false;
            dgvOrdersData.RowHeadersWidth = 51;
            dgvOrdersData.Size = new Size(1254, 237);
            dgvOrdersData.TabIndex = 0;
            dgvOrdersData.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvOrdersData.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvOrdersData.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Black;
            dgvOrdersData.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvOrdersData.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvOrdersData.ThemeStyle.BackColor = Color.FromArgb(254, 248, 245);
            dgvOrdersData.ThemeStyle.GridColor = Color.FromArgb(238, 238, 239);
            dgvOrdersData.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(253, 248, 244);
            dgvOrdersData.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvOrdersData.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvOrdersData.ThemeStyle.HeaderStyle.ForeColor = Color.Black;
            dgvOrdersData.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvOrdersData.ThemeStyle.HeaderStyle.Height = 32;
            dgvOrdersData.ThemeStyle.ReadOnly = true;
            dgvOrdersData.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvOrdersData.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrdersData.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvOrdersData.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvOrdersData.ThemeStyle.RowsStyle.Height = 29;
            dgvOrdersData.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(254, 121, 13);
            dgvOrdersData.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Iskoola Pota", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(254, 120, 18);
            lblTotal.Location = new Point(987, 251);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(95, 27);
            lblTotal.TabIndex = 32;
            lblTotal.Text = "lblTotal";
            // 
            // ctrOrderCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlDetails);
            Controls.Add(pnlHeader);
            Name = "ctrOrderCard";
            Size = new Size(1257, 427);
            Load += ctrOrderCard_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrdersData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private PictureBox pictureBox1;
        private Label lblSubPrice;
        private Label lblOrderDate;
        private Label lblOrderID;
        private Guna.UI2.WinForms.Guna2Button btnExpand;
        private Panel pnlDetails;
        private Label lblTotal;
        private Panel panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvOrdersData;
        private Label lblAddress;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Label lblCount;
        private Guna.UI2.WinForms.Guna2Panel pnlStatus;
        private Label lblStatus;
        private Label label1;
    }
}
