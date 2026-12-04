namespace WindowsFormsApp1
{
    partial class set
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
            this.btn訂單查詢 = new System.Windows.Forms.Button();
            this.btn品項管理 = new System.Windows.Forms.Button();
            this.btn營收 = new System.Windows.Forms.Button();
            this.btn員工功能 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn返回選單 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn訂單查詢
            // 
            this.btn訂單查詢.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn訂單查詢.Location = new System.Drawing.Point(12, 89);
            this.btn訂單查詢.Name = "btn訂單查詢";
            this.btn訂單查詢.Size = new System.Drawing.Size(124, 124);
            this.btn訂單查詢.TabIndex = 0;
            this.btn訂單查詢.Text = "訂單管理";
            this.btn訂單查詢.UseVisualStyleBackColor = true;
            this.btn訂單查詢.Click += new System.EventHandler(this.btn訂單查詢_Click);
            // 
            // btn品項管理
            // 
            this.btn品項管理.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn品項管理.Location = new System.Drawing.Point(208, 89);
            this.btn品項管理.Name = "btn品項管理";
            this.btn品項管理.Size = new System.Drawing.Size(124, 124);
            this.btn品項管理.TabIndex = 1;
            this.btn品項管理.Text = "品項管理";
            this.btn品項管理.UseVisualStyleBackColor = true;
            this.btn品項管理.Click += new System.EventHandler(this.btn品項管理_Click);
            // 
            // btn營收
            // 
            this.btn營收.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn營收.Location = new System.Drawing.Point(12, 240);
            this.btn營收.Name = "btn營收";
            this.btn營收.Size = new System.Drawing.Size(124, 124);
            this.btn營收.TabIndex = 3;
            this.btn營收.Text = "當日販售查詢";
            this.btn營收.UseVisualStyleBackColor = true;
            this.btn營收.Click += new System.EventHandler(this.btn營收_Click);
            // 
            // btn員工功能
            // 
            this.btn員工功能.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn員工功能.Location = new System.Drawing.Point(208, 240);
            this.btn員工功能.Name = "btn員工功能";
            this.btn員工功能.Size = new System.Drawing.Size(124, 124);
            this.btn員工功能.TabIndex = 4;
            this.btn員工功能.Text = "員工功能";
            this.btn員工功能.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(125, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 31);
            this.label1.TabIndex = 6;
            this.label1.Text = "其他功能";
            // 
            // btn返回選單
            // 
            this.btn返回選單.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn返回選單.Location = new System.Drawing.Point(120, 459);
            this.btn返回選單.Name = "btn返回選單";
            this.btn返回選單.Size = new System.Drawing.Size(120, 60);
            this.btn返回選單.TabIndex = 70;
            this.btn返回選單.Text = "返回點餐";
            this.btn返回選單.UseVisualStyleBackColor = true;
            this.btn返回選單.Click += new System.EventHandler(this.btn返回選單_Click);
            // 
            // set
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(344, 531);
            this.Controls.Add(this.btn返回選單);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn員工功能);
            this.Controls.Add(this.btn營收);
            this.Controls.Add(this.btn品項管理);
            this.Controls.Add(this.btn訂單查詢);
            this.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "set";
            this.Text = "其他功能";
            this.Load += new System.EventHandler(this.set_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn訂單查詢;
        private System.Windows.Forms.Button btn品項管理;
        private System.Windows.Forms.Button btn營收;
        private System.Windows.Forms.Button btn員工功能;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn返回選單;
    }
}