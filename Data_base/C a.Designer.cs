namespace Data_base
{
    partial class C_a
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
            this.txbContraNN = new System.Windows.Forms.TextBox();
            this.txbContraN = new System.Windows.Forms.TextBox();
            this.txbContra = new System.Windows.Forms.TextBox();
            this.btnGuard = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txbContraNN
            // 
            this.txbContraNN.Location = new System.Drawing.Point(258, 234);
            this.txbContraNN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txbContraNN.Name = "txbContraNN";
            this.txbContraNN.Size = new System.Drawing.Size(207, 22);
            this.txbContraNN.TabIndex = 13;
            this.txbContraNN.TextChanged += new System.EventHandler(this.txbContraNN_TextChanged);
            // 
            // txbContraN
            // 
            this.txbContraN.Location = new System.Drawing.Point(258, 155);
            this.txbContraN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txbContraN.Name = "txbContraN";
            this.txbContraN.Size = new System.Drawing.Size(201, 22);
            this.txbContraN.TabIndex = 12;
            this.txbContraN.TextChanged += new System.EventHandler(this.txbContraN_TextChanged);
            // 
            // txbContra
            // 
            this.txbContra.Location = new System.Drawing.Point(258, 93);
            this.txbContra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txbContra.Name = "txbContra";
            this.txbContra.Size = new System.Drawing.Size(208, 22);
            this.txbContra.TabIndex = 11;
            this.txbContra.TextChanged += new System.EventHandler(this.txbContra_TextChanged);
            // 
            // btnGuard
            // 
            this.btnGuard.Location = new System.Drawing.Point(322, 267);
            this.btnGuard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuard.Name = "btnGuard";
            this.btnGuard.Size = new System.Drawing.Size(75, 30);
            this.btnGuard.TabIndex = 10;
            this.btnGuard.Text = "Guardar";
            this.btnGuard.UseVisualStyleBackColor = true;
            this.btnGuard.Click += new System.EventHandler(this.btnGuard_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(247, 194);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(195, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "Ingrese de nuevo la contraseña";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(247, 137);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(176, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "Ingrese la nueva contraseña";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(247, 63);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Ingrese su contraseña";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // C_a
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.txbContraNN);
            this.Controls.Add(this.txbContraN);
            this.Controls.Add(this.txbContra);
            this.Controls.Add(this.btnGuard);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "C_a";
            this.Text = "C_a";
            this.Load += new System.EventHandler(this.C_a_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbContraNN;
        private System.Windows.Forms.TextBox txbContraN;
        private System.Windows.Forms.TextBox txbContra;
        private System.Windows.Forms.Button btnGuard;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
    }
}