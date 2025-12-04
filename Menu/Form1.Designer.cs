namespace Menu
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBxMenu = new System.Windows.Forms.ListBox();
            this.listBxPrice = new System.Windows.Forms.ListBox();
            this.btnMorethan3 = new System.Windows.Forms.Button();
            this.btnLessThan3 = new System.Windows.Forms.Button();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBxMenu
            // 
            this.listBxMenu.FormattingEnabled = true;
            this.listBxMenu.Location = new System.Drawing.Point(21, 29);
            this.listBxMenu.Name = "listBxMenu";
            this.listBxMenu.Size = new System.Drawing.Size(151, 108);
            this.listBxMenu.TabIndex = 0;
            // 
            // listBxPrice
            // 
            this.listBxPrice.FormattingEnabled = true;
            this.listBxPrice.Location = new System.Drawing.Point(178, 29);
            this.listBxPrice.Name = "listBxPrice";
            this.listBxPrice.Size = new System.Drawing.Size(120, 95);
            this.listBxPrice.TabIndex = 1;
            // 
            // btnMorethan3
            // 
            this.btnMorethan3.Location = new System.Drawing.Point(31, 161);
            this.btnMorethan3.Name = "btnMorethan3";
            this.btnMorethan3.Size = new System.Drawing.Size(110, 39);
            this.btnMorethan3.TabIndex = 2;
            this.btnMorethan3.Text = "Show Items More than $3";
            this.btnMorethan3.UseVisualStyleBackColor = true;
            this.btnMorethan3.Click += new System.EventHandler(this.btnMorethan3_Click);
            // 
            // btnLessThan3
            // 
            this.btnLessThan3.Location = new System.Drawing.Point(167, 154);
            this.btnLessThan3.Name = "btnLessThan3";
            this.btnLessThan3.Size = new System.Drawing.Size(131, 46);
            this.btnLessThan3.TabIndex = 4;
            this.btnLessThan3.Text = "Show Items Less than $3";
            this.btnLessThan3.UseVisualStyleBackColor = true;
            this.btnLessThan3.Click += new System.EventHandler(this.btnLessThan3_Click);
            // 
            // btnAll
            // 
            this.btnAll.Location = new System.Drawing.Point(106, 218);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(75, 23);
            this.btnAll.TabIndex = 5;
            this.btnAll.Text = "Show All";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(323, 244);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 279);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAll);
            this.Controls.Add(this.btnLessThan3);
            this.Controls.Add(this.btnMorethan3);
            this.Controls.Add(this.listBxPrice);
            this.Controls.Add(this.listBxMenu);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBxMenu;
        private System.Windows.Forms.ListBox listBxPrice;
        private System.Windows.Forms.Button btnMorethan3;
        private System.Windows.Forms.Button btnLessThan3;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnExit;
    }
}

