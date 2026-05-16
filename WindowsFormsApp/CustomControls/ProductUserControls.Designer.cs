namespace WindowsFormsApp.CustomControls
{
    partial class ProductUserControls
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.categoryAndNameLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.supplierLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.unitLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.discountLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(22, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(111, 125);
            this.panel1.TabIndex = 0;
            this.panel1.Click += new System.EventHandler(this.panel1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.stockLabel);
            this.panel2.Controls.Add(this.unitLabel);
            this.panel2.Controls.Add(this.priceLabel);
            this.panel2.Controls.Add(this.supplierLabel);
            this.panel2.Controls.Add(this.manufacturerLabel);
            this.panel2.Controls.Add(this.descriptionLabel);
            this.panel2.Controls.Add(this.categoryAndNameLabel);
            this.panel2.Location = new System.Drawing.Point(139, 13);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(480, 125);
            this.panel2.TabIndex = 1;
            this.panel2.Click += new System.EventHandler(this.panel1_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.discountLabel);
            this.panel3.Location = new System.Drawing.Point(625, 13);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(111, 125);
            this.panel3.TabIndex = 1;
            this.panel3.Click += new System.EventHandler(this.panel1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(111, 125);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.panel1_Click);
            // 
            // categoryAndNameLabel
            // 
            this.categoryAndNameLabel.AutoSize = true;
            this.categoryAndNameLabel.Location = new System.Drawing.Point(16, 7);
            this.categoryAndNameLabel.Name = "categoryAndNameLabel";
            this.categoryAndNameLabel.Size = new System.Drawing.Size(35, 13);
            this.categoryAndNameLabel.TabIndex = 0;
            this.categoryAndNameLabel.Text = "label1";
            this.categoryAndNameLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(17, 23);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(35, 13);
            this.descriptionLabel.TabIndex = 1;
            this.descriptionLabel.Text = "label2";
            this.descriptionLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // manufacturerLabel
            // 
            this.manufacturerLabel.AutoSize = true;
            this.manufacturerLabel.Location = new System.Drawing.Point(17, 40);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(35, 13);
            this.manufacturerLabel.TabIndex = 2;
            this.manufacturerLabel.Text = "label3";
            this.manufacturerLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // supplierLabel
            // 
            this.supplierLabel.AutoSize = true;
            this.supplierLabel.Location = new System.Drawing.Point(18, 55);
            this.supplierLabel.Name = "supplierLabel";
            this.supplierLabel.Size = new System.Drawing.Size(35, 13);
            this.supplierLabel.TabIndex = 3;
            this.supplierLabel.Text = "label4";
            this.supplierLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // priceLabel
            // 
            this.priceLabel.AutoSize = true;
            this.priceLabel.Location = new System.Drawing.Point(18, 71);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(35, 13);
            this.priceLabel.TabIndex = 4;
            this.priceLabel.Text = "label5";
            this.priceLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // unitLabel
            // 
            this.unitLabel.AutoSize = true;
            this.unitLabel.Location = new System.Drawing.Point(18, 84);
            this.unitLabel.Name = "unitLabel";
            this.unitLabel.Size = new System.Drawing.Size(35, 13);
            this.unitLabel.TabIndex = 5;
            this.unitLabel.Text = "label6";
            this.unitLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(18, 99);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 6;
            this.stockLabel.Text = "label7";
            this.stockLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // discountLabel
            // 
            this.discountLabel.AutoSize = true;
            this.discountLabel.Location = new System.Drawing.Point(31, 55);
            this.discountLabel.Name = "discountLabel";
            this.discountLabel.Size = new System.Drawing.Size(35, 13);
            this.discountLabel.TabIndex = 7;
            this.discountLabel.Text = "label8";
            this.discountLabel.Click += new System.EventHandler(this.panel1_Click);
            // 
            // ProductUserControls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ProductUserControls";
            this.Size = new System.Drawing.Size(740, 150);
            this.Click += new System.EventHandler(this.panel1_Click);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Label unitLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label supplierLabel;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label categoryAndNameLabel;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label discountLabel;
    }
}
