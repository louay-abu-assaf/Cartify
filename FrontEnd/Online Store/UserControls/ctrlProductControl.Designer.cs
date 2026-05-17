namespace Online_Store
{
    partial class ctrlProductControl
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
            pbProductImage = new Guna.UI2.WinForms.Guna2PictureBox();
            lblProductName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblProductPrice = new Guna.UI2.WinForms.Guna2HtmlLabel();
            bynAddToCart = new Guna.UI2.WinForms.Guna2Button();
            btnBuyNow = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pbProductImage).BeginInit();
            SuspendLayout();
            // 
            // pbProductImage
            // 
            pbProductImage.CustomizableEdges = customizableEdges1;
            pbProductImage.ImageRotate = 0F;
            pbProductImage.Location = new Point(0, 0);
            pbProductImage.Name = "pbProductImage";
            pbProductImage.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pbProductImage.Size = new Size(246, 166);
            pbProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbProductImage.TabIndex = 0;
            pbProductImage.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.BackColor = Color.Transparent;
            lblProductName.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductName.Location = new Point(5, 179);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(101, 21);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Product Name";
            // 
            // lblProductPrice
            // 
            lblProductPrice.BackColor = Color.Transparent;
            lblProductPrice.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProductPrice.Location = new Point(10, 211);
            lblProductPrice.Name = "lblProductPrice";
            lblProductPrice.Size = new Size(33, 24);
            lblProductPrice.TabIndex = 2;
            lblProductPrice.Text = "00$";
            // 
            // bynAddToCart
            // 
            bynAddToCart.BorderColor = Color.FromArgb(254, 121, 18);
            bynAddToCart.BorderRadius = 10;
            bynAddToCart.BorderThickness = 2;
            bynAddToCart.CustomizableEdges = customizableEdges3;
            bynAddToCart.DisabledState.BorderColor = Color.DarkGray;
            bynAddToCart.DisabledState.CustomBorderColor = Color.DarkGray;
            bynAddToCart.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            bynAddToCart.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            bynAddToCart.FillColor = Color.FromArgb(254, 121, 18);
            bynAddToCart.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bynAddToCart.ForeColor = Color.Black;
            bynAddToCart.Location = new Point(126, 257);
            bynAddToCart.Name = "bynAddToCart";
            bynAddToCart.ShadowDecoration.CustomizableEdges = customizableEdges4;
            bynAddToCart.Size = new Size(114, 32);
            bynAddToCart.TabIndex = 10;
            bynAddToCart.Text = "Add To Cart";
            bynAddToCart.Click += bynAddToCart_Click;
            // 
            // btnBuyNow
            // 
            btnBuyNow.BorderColor = Color.FromArgb(26, 35, 54);
            btnBuyNow.BorderRadius = 10;
            btnBuyNow.BorderThickness = 2;
            btnBuyNow.CustomizableEdges = customizableEdges5;
            btnBuyNow.DisabledState.BorderColor = Color.DarkGray;
            btnBuyNow.DisabledState.CustomBorderColor = Color.DarkGray;
            btnBuyNow.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnBuyNow.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnBuyNow.FillColor = Color.FromArgb(26, 35, 54);
            btnBuyNow.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuyNow.ForeColor = Color.WhiteSmoke;
            btnBuyNow.Location = new Point(7, 257);
            btnBuyNow.Name = "btnBuyNow";
            btnBuyNow.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnBuyNow.Size = new Size(113, 32);
            btnBuyNow.TabIndex = 11;
            btnBuyNow.Text = "Buy Now";
            btnBuyNow.Click += guna2Button2_Click;
            // 
            // ProductControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnBuyNow);
            Controls.Add(bynAddToCart);
            Controls.Add(lblProductPrice);
            Controls.Add(lblProductName);
            Controls.Add(pbProductImage);
            Name = "ProductControl";
            Size = new Size(246, 307);
            ((System.ComponentModel.ISupportInitialize)pbProductImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pbProductImage;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProductName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProductPrice;
        private Guna.UI2.WinForms.Guna2Button bynAddToCart;
        private Guna.UI2.WinForms.Guna2Button btnBuyNow;
    }
}
