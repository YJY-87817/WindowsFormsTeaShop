namespace WindowsFormsApp1
{
    partial class checkout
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
            this.listBox訂單 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn結帳 = new System.Windows.Forms.Button();
            this.btn返回 = new System.Windows.Forms.Button();
            this.btn輸出 = new System.Windows.Forms.Button();
            this.btnDelAll = new System.Windows.Forms.Button();
            this.btnDelOne = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txt杯數 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt總額 = new System.Windows.Forms.TextBox();
            this.chk手提袋 = new System.Windows.Forms.CheckBox();
            this.lbl大小 = new System.Windows.Forms.Label();
            this.btn新增下一筆 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox訂單
            // 
            this.listBox訂單.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listBox訂單.FormattingEnabled = true;
            this.listBox訂單.ItemHeight = 24;
            this.listBox訂單.Location = new System.Drawing.Point(12, 38);
            this.listBox訂單.Name = "listBox訂單";
            this.listBox訂單.Size = new System.Drawing.Size(450, 628);
            this.listBox訂單.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(333, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "結帳";
            // 
            // btn結帳
            // 
            this.btn結帳.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn結帳.Location = new System.Drawing.Point(531, 429);
            this.btn結帳.Name = "btn結帳";
            this.btn結帳.Size = new System.Drawing.Size(132, 78);
            this.btn結帳.TabIndex = 3;
            this.btn結帳.Text = "結帳送出";
            this.btn結帳.UseVisualStyleBackColor = true;
            this.btn結帳.Click += new System.EventHandler(this.btn結帳_Click);
            // 
            // btn返回
            // 
            this.btn返回.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn返回.Location = new System.Drawing.Point(531, 177);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(132, 78);
            this.btn返回.TabIndex = 4;
            this.btn返回.Text = "返回點餐";
            this.btn返回.UseVisualStyleBackColor = true;
            this.btn返回.Click += new System.EventHandler(this.btn返回_Click);
            // 
            // btn輸出
            // 
            this.btn輸出.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn輸出.Location = new System.Drawing.Point(531, 513);
            this.btn輸出.Name = "btn輸出";
            this.btn輸出.Size = new System.Drawing.Size(132, 78);
            this.btn輸出.TabIndex = 5;
            this.btn輸出.Text = "輸出訂單";
            this.btn輸出.UseVisualStyleBackColor = true;
            this.btn輸出.Click += new System.EventHandler(this.btn輸出_Click);
            // 
            // btnDelAll
            // 
            this.btnDelAll.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnDelAll.Location = new System.Drawing.Point(531, 345);
            this.btnDelAll.Name = "btnDelAll";
            this.btnDelAll.Size = new System.Drawing.Size(132, 78);
            this.btnDelAll.TabIndex = 6;
            this.btnDelAll.Text = "全部刪除";
            this.btnDelAll.UseVisualStyleBackColor = true;
            this.btnDelAll.Click += new System.EventHandler(this.btnDelAll_Click);
            // 
            // btnDelOne
            // 
            this.btnDelOne.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnDelOne.Location = new System.Drawing.Point(531, 261);
            this.btnDelOne.Name = "btnDelOne";
            this.btnDelOne.Size = new System.Drawing.Size(132, 78);
            this.btnDelOne.TabIndex = 7;
            this.btnDelOne.Text = "刪除品項";
            this.btnDelOne.UseVisualStyleBackColor = true;
            this.btnDelOne.Click += new System.EventHandler(this.btnDelOne_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(489, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 26);
            this.label2.TabIndex = 8;
            this.label2.Text = "共";
            // 
            // txt杯數
            // 
            this.txt杯數.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt杯數.Location = new System.Drawing.Point(528, 38);
            this.txt杯數.Name = "txt杯數";
            this.txt杯數.Size = new System.Drawing.Size(133, 35);
            this.txt杯數.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(667, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 26);
            this.label3.TabIndex = 10;
            this.label3.Text = "杯";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(667, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 26);
            this.label4.TabIndex = 11;
            this.label4.Text = "元";
            // 
            // txt總額
            // 
            this.txt總額.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txt總額.Location = new System.Drawing.Point(528, 105);
            this.txt總額.Name = "txt總額";
            this.txt總額.Size = new System.Drawing.Size(133, 35);
            this.txt總額.TabIndex = 12;
            // 
            // chk手提袋
            // 
            this.chk手提袋.AutoSize = true;
            this.chk手提袋.Location = new System.Drawing.Point(529, 146);
            this.chk手提袋.Name = "chk手提袋";
            this.chk手提袋.Size = new System.Drawing.Size(77, 25);
            this.chk手提袋.TabIndex = 13;
            this.chk手提袋.Text = "手提袋";
            this.chk手提袋.UseVisualStyleBackColor = true;
            this.chk手提袋.CheckedChanged += new System.EventHandler(this.chk手提袋_CheckedChanged);
            // 
            // lbl大小
            // 
            this.lbl大小.AutoSize = true;
            this.lbl大小.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbl大小.Location = new System.Drawing.Point(526, 76);
            this.lbl大小.Name = "lbl大小";
            this.lbl大小.Size = new System.Drawing.Size(80, 26);
            this.lbl大小.TabIndex = 14;
            this.lbl大小.Text = "0大0小";
            // 
            // btn新增下一筆
            // 
            this.btn新增下一筆.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn新增下一筆.Location = new System.Drawing.Point(531, 597);
            this.btn新增下一筆.Name = "btn新增下一筆";
            this.btn新增下一筆.Size = new System.Drawing.Size(132, 78);
            this.btn新增下一筆.TabIndex = 15;
            this.btn新增下一筆.Text = "新增下一筆";
            this.btn新增下一筆.UseVisualStyleBackColor = true;
            this.btn新增下一筆.Click += new System.EventHandler(this.btn新增下一筆_Click);
            // 
            // checkout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(713, 681);
            this.Controls.Add(this.btn新增下一筆);
            this.Controls.Add(this.lbl大小);
            this.Controls.Add(this.chk手提袋);
            this.Controls.Add(this.txt總額);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt杯數);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnDelOne);
            this.Controls.Add(this.btnDelAll);
            this.Controls.Add(this.btn輸出);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn結帳);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox訂單);
            this.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "checkout";
            this.Text = "結帳";
            this.Load += new System.EventHandler(this.checkout_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox訂單;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn結帳;
        private System.Windows.Forms.Button btn返回;
        private System.Windows.Forms.Button btn輸出;
        private System.Windows.Forms.Button btnDelAll;
        private System.Windows.Forms.Button btnDelOne;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt杯數;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt總額;
        private System.Windows.Forms.CheckBox chk手提袋;
        private System.Windows.Forms.Label lbl大小;
        private System.Windows.Forms.Button btn新增下一筆;
    }
}