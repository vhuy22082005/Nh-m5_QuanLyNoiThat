using System;

namespace XML_QLNOITHAT.UI
{
    partial class QuanLyDoanhThu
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButtonNam = new System.Windows.Forms.RadioButton();
            this.radioButtonThang = new System.Windows.Forms.RadioButton();
            this.radioButtonTuan = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnXuatDoanhThu = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButtonNam);
            this.groupBox1.Controls.Add(this.radioButtonThang);
            this.groupBox1.Controls.Add(this.radioButtonTuan);
            this.groupBox1.Location = new System.Drawing.Point(13, 64);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(411, 80);
            this.groupBox1.TabIndex = 71;
            this.groupBox1.TabStop = false;
            // 
            // radioButtonNam
            // 
            this.radioButtonNam.AutoSize = true;
            this.radioButtonNam.Location = new System.Drawing.Point(297, 33);
            this.radioButtonNam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radioButtonNam.Name = "radioButtonNam";
            this.radioButtonNam.Size = new System.Drawing.Size(87, 29);
            this.radioButtonNam.TabIndex = 2;
            this.radioButtonNam.TabStop = true;
            this.radioButtonNam.Text = "Năm";
            this.radioButtonNam.UseVisualStyleBackColor = true;
            // 
            // radioButtonThang
            // 
            this.radioButtonThang.AutoSize = true;
            this.radioButtonThang.Location = new System.Drawing.Point(133, 33);
            this.radioButtonThang.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radioButtonThang.Name = "radioButtonThang";
            this.radioButtonThang.Size = new System.Drawing.Size(104, 29);
            this.radioButtonThang.TabIndex = 1;
            this.radioButtonThang.TabStop = true;
            this.radioButtonThang.Text = "Tháng";
            this.radioButtonThang.UseVisualStyleBackColor = true;
            // 
            // radioButtonTuan
            // 
            this.radioButtonTuan.AutoSize = true;
            this.radioButtonTuan.Location = new System.Drawing.Point(15, 33);
            this.radioButtonTuan.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radioButtonTuan.Name = "radioButtonTuan";
            this.radioButtonTuan.Size = new System.Drawing.Size(92, 29);
            this.radioButtonTuan.TabIndex = 0;
            this.radioButtonTuan.TabStop = true;
            this.radioButtonTuan.Text = "Tuần";
            this.radioButtonTuan.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(12, 22);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(336, 37);
            this.label8.TabIndex = 70;
            this.label8.Text = "Xuất doanh thu theo:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(19, 219);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(850, 282);
            this.dataGridView1.TabIndex = 69;
            // 
            // btnXuatDoanhThu
            // 
            this.btnXuatDoanhThu.Location = new System.Drawing.Point(632, 80);
            this.btnXuatDoanhThu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXuatDoanhThu.Name = "btnXuatDoanhThu";
            this.btnXuatDoanhThu.Size = new System.Drawing.Size(237, 64);
            this.btnXuatDoanhThu.TabIndex = 72;
            this.btnXuatDoanhThu.Text = "Xuất doanh thu";
            this.btnXuatDoanhThu.UseVisualStyleBackColor = true;
            this.btnXuatDoanhThu.Click += new System.EventHandler(this.btnXuatDoanhThu_Click);
            // 
            // QuanLyDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(896, 539);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnXuatDoanhThu);
            this.Name = "QuanLyDoanhThu";
            this.Text = "QuanLyDoanhThu";
            this.Load += new System.EventHandler(this.QuanLyDoanhThu_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonNam;
        private System.Windows.Forms.RadioButton radioButtonThang;
        private System.Windows.Forms.RadioButton radioButtonTuan;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnXuatDoanhThu;
    }
}