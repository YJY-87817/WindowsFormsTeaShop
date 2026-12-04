namespace WindowsFormsApp1
{
    partial class Dailysales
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
            this.dtpSelect = new System.Windows.Forms.DateTimePicker();
            this.lbl1 = new System.Windows.Forms.Label();
            this.btnSelect = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn輸出 = new System.Windows.Forms.Button();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // dtpSelect
            // 
            this.dtpSelect.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSelect.Location = new System.Drawing.Point(42, 304);
            this.dtpSelect.Name = "dtpSelect";
            this.dtpSelect.Size = new System.Drawing.Size(150, 35);
            this.dtpSelect.TabIndex = 0;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(262, 9);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(180, 26);
            this.lbl1.TabIndex = 1;
            this.lbl1.Text = "營收查詢";
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(382, 300);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(95, 42);
            this.btnSelect.TabIndex = 2;
            this.btnSelect.Text = "查詢";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(42, 38);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(536, 256);
            this.textBox1.TabIndex = 3;
            // 
            // btn輸出
            // 
            this.btn輸出.Location = new System.Drawing.Point(483, 300);
            this.btn輸出.Name = "btn輸出";
            this.btn輸出.Size = new System.Drawing.Size(95, 42);
            this.btn輸出.TabIndex = 4;
            this.btn輸出.Text = "輸出";
            this.btn輸出.UseVisualStyleBackColor = true;
            this.btn輸出.Click += new System.EventHandler(this.btn輸出_Click);
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(226, 304);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(150, 35);
            this.dtpEnd.TabIndex = 5;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(194, 309);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(30, 26);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "～";
            // 
            // Dailysales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(624, 356);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.btn輸出);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.dtpSelect);
            this.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Dailysales";
            this.Text = "營收查詢";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpSelect;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn輸出;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblTo;
    }
}