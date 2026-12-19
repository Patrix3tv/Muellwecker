namespace Projekt_Müllwecker
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnaltpapier = new System.Windows.Forms.Button();
            this.btnsondermuell = new System.Windows.Forms.Button();
            this.btngelbetonne = new System.Windows.Forms.Button();
            this.btnbiomuell = new System.Windows.Forms.Button();
            this.btnrestmuell = new System.Windows.Forms.Button();
            this.lblAbfuhrtermin = new System.Windows.Forms.Label();
            this.btnBestätigen = new System.Windows.Forms.Button();
            this.btnBeednden = new System.Windows.Forms.Button();
            this.txtMüll = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.btnanzeige = new System.Windows.Forms.Button();
            this.lblTonne2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Aquamarine;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(28, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Remondis Müllwecker ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Aquamarine;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(482, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nächster Abfuhrtermin:";
            // 
            // btnaltpapier
            // 
            this.btnaltpapier.BackColor = System.Drawing.Color.Blue;
            this.btnaltpapier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaltpapier.ForeColor = System.Drawing.Color.Gray;
            this.btnaltpapier.Location = new System.Drawing.Point(31, 84);
            this.btnaltpapier.Name = "btnaltpapier";
            this.btnaltpapier.Size = new System.Drawing.Size(78, 43);
            this.btnaltpapier.TabIndex = 2;
            this.btnaltpapier.Text = "Altpapier";
            this.btnaltpapier.UseVisualStyleBackColor = false;
            this.btnaltpapier.Click += new System.EventHandler(this.btnaltpapier_Click);
            // 
            // btnsondermuell
            // 
            this.btnsondermuell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnsondermuell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsondermuell.ForeColor = System.Drawing.Color.Gray;
            this.btnsondermuell.Location = new System.Drawing.Point(31, 325);
            this.btnsondermuell.Name = "btnsondermuell";
            this.btnsondermuell.Size = new System.Drawing.Size(78, 43);
            this.btnsondermuell.TabIndex = 3;
            this.btnsondermuell.Text = "Sondermüll";
            this.btnsondermuell.UseVisualStyleBackColor = false;
            this.btnsondermuell.Click += new System.EventHandler(this.btnsondermuell_Click);
            // 
            // btngelbetonne
            // 
            this.btngelbetonne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btngelbetonne.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngelbetonne.ForeColor = System.Drawing.Color.Gray;
            this.btngelbetonne.Location = new System.Drawing.Point(31, 205);
            this.btngelbetonne.Name = "btngelbetonne";
            this.btngelbetonne.Size = new System.Drawing.Size(78, 43);
            this.btngelbetonne.TabIndex = 5;
            this.btngelbetonne.Text = "Gelbe Tonne";
            this.btngelbetonne.UseVisualStyleBackColor = false;
            this.btngelbetonne.Click += new System.EventHandler(this.btngelbetonne_Click);
            // 
            // btnbiomuell
            // 
            this.btnbiomuell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnbiomuell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbiomuell.ForeColor = System.Drawing.Color.Gray;
            this.btnbiomuell.Location = new System.Drawing.Point(31, 145);
            this.btnbiomuell.Name = "btnbiomuell";
            this.btnbiomuell.Size = new System.Drawing.Size(78, 43);
            this.btnbiomuell.TabIndex = 4;
            this.btnbiomuell.Text = "Biomüll";
            this.btnbiomuell.UseVisualStyleBackColor = false;
            this.btnbiomuell.Click += new System.EventHandler(this.btnbiomuell_Click);
            // 
            // btnrestmuell
            // 
            this.btnrestmuell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrestmuell.ForeColor = System.Drawing.Color.DarkGray;
            this.btnrestmuell.Location = new System.Drawing.Point(31, 266);
            this.btnrestmuell.Name = "btnrestmuell";
            this.btnrestmuell.Size = new System.Drawing.Size(78, 43);
            this.btnrestmuell.TabIndex = 7;
            this.btnrestmuell.Text = "Restmüll";
            this.btnrestmuell.UseVisualStyleBackColor = true;
            this.btnrestmuell.Click += new System.EventHandler(this.btnrestmuell_Click);
            // 
            // lblAbfuhrtermin
            // 
            this.lblAbfuhrtermin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblAbfuhrtermin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblAbfuhrtermin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAbfuhrtermin.Location = new System.Drawing.Point(484, 59);
            this.lblAbfuhrtermin.Name = "lblAbfuhrtermin";
            this.lblAbfuhrtermin.Size = new System.Drawing.Size(179, 40);
            this.lblAbfuhrtermin.TabIndex = 8;
            this.lblAbfuhrtermin.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnBestätigen
            // 
            this.btnBestätigen.Image = ((System.Drawing.Image)(resources.GetObject("btnBestätigen.Image")));
            this.btnBestätigen.Location = new System.Drawing.Point(148, 266);
            this.btnBestätigen.Name = "btnBestätigen";
            this.btnBestätigen.Size = new System.Drawing.Size(154, 43);
            this.btnBestätigen.TabIndex = 10;
            this.btnBestätigen.Text = "Bestätigen";
            this.btnBestätigen.UseVisualStyleBackColor = true;
            this.btnBestätigen.Click += new System.EventHandler(this.btnBestätigen_Click);
            // 
            // btnBeednden
            // 
            this.btnBeednden.Location = new System.Drawing.Point(484, 273);
            this.btnBeednden.Name = "btnBeednden";
            this.btnBeednden.Size = new System.Drawing.Size(92, 45);
            this.btnBeednden.TabIndex = 11;
            this.btnBeednden.Text = "Beenden";
            this.btnBeednden.UseVisualStyleBackColor = true;
            this.btnBeednden.Click += new System.EventHandler(this.btnBeednden_Click);
            // 
            // txtMüll
            // 
            this.txtMüll.Location = new System.Drawing.Point(31, 386);
            this.txtMüll.Name = "txtMüll";
            this.txtMüll.Size = new System.Drawing.Size(79, 20);
            this.txtMüll.TabIndex = 12;
            this.txtMüll.Visible = false;
            this.txtMüll.TextChanged += new System.EventHandler(this.txtMüll_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Aquamarine;
            this.label3.Location = new System.Drawing.Point(146, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Abfuhrdatum eingeben:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Aquamarine;
            this.label4.Location = new System.Drawing.Point(28, 59);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Müllsorte wählen:";
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.monthCalendar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthCalendar1.Location = new System.Drawing.Point(148, 80);
            this.monthCalendar1.Margin = new System.Windows.Forms.Padding(7);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 15;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // btnanzeige
            // 
            this.btnanzeige.Image = ((System.Drawing.Image)(resources.GetObject("btnanzeige.Image")));
            this.btnanzeige.Location = new System.Drawing.Point(484, 141);
            this.btnanzeige.Name = "btnanzeige";
            this.btnanzeige.Size = new System.Drawing.Size(174, 50);
            this.btnanzeige.TabIndex = 16;
            this.btnanzeige.Text = "Anzeigen";
            this.btnanzeige.UseVisualStyleBackColor = true;
            this.btnanzeige.Click += new System.EventHandler(this.btnanzeige_Click);
            // 
            // lblTonne2
            // 
            this.lblTonne2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTonne2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblTonne2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTonne2.Location = new System.Drawing.Point(484, 99);
            this.lblTonne2.Name = "lblTonne2";
            this.lblTonne2.Size = new System.Drawing.Size(179, 39);
            this.lblTonne2.TabIndex = 17;
            this.lblTonne2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(756, 450);
            this.Controls.Add(this.lblTonne2);
            this.Controls.Add(this.btnanzeige);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtMüll);
            this.Controls.Add(this.btnBeednden);
            this.Controls.Add(this.btnBestätigen);
            this.Controls.Add(this.lblAbfuhrtermin);
            this.Controls.Add(this.btnrestmuell);
            this.Controls.Add(this.btngelbetonne);
            this.Controls.Add(this.btnbiomuell);
            this.Controls.Add(this.btnsondermuell);
            this.Controls.Add(this.btnaltpapier);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnaltpapier;
        private System.Windows.Forms.Button btnsondermuell;
        private System.Windows.Forms.Button btngelbetonne;
        private System.Windows.Forms.Button btnbiomuell;
        private System.Windows.Forms.Button btnrestmuell;
        private System.Windows.Forms.Label lblAbfuhrtermin;
        private System.Windows.Forms.Button btnBestätigen;
        private System.Windows.Forms.Button btnBeednden;
        private System.Windows.Forms.TextBox txtMüll;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Button btnanzeige;
        private System.Windows.Forms.Label lblTonne2;
    }
}

