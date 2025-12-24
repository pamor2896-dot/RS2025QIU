namespace RSImage20225H {
    partial class FrecomponentFilter {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.radioButtonDT = new System.Windows.Forms.RadioButton();
            this.radioButtonDZ = new System.Windows.Forms.RadioButton();
            this.radioButtonDaiTong = new System.Windows.Forms.RadioButton();
            this.radioButtonGaoTong = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.radiosOuter = new System.Windows.Forms.NumericUpDown();
            this.radiosinner = new System.Windows.Forms.NumericUpDown();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.textBoxSaveFilePath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.radiosOuter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiosinner)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // radioButtonDT
            // 
            this.radioButtonDT.AutoSize = true;
            this.radioButtonDT.Location = new System.Drawing.Point(36, 160);
            this.radioButtonDT.Name = "radioButtonDT";
            this.radioButtonDT.Size = new System.Drawing.Size(105, 22);
            this.radioButtonDT.TabIndex = 0;
            this.radioButtonDT.TabStop = true;
            this.radioButtonDT.Text = "低通滤波";
            this.radioButtonDT.UseVisualStyleBackColor = true;
            this.radioButtonDT.CheckedChanged += new System.EventHandler(this.radioButtonDT_CheckedChanged);
            // 
            // radioButtonDZ
            // 
            this.radioButtonDZ.AutoSize = true;
            this.radioButtonDZ.Location = new System.Drawing.Point(36, 214);
            this.radioButtonDZ.Name = "radioButtonDZ";
            this.radioButtonDZ.Size = new System.Drawing.Size(105, 22);
            this.radioButtonDZ.TabIndex = 1;
            this.radioButtonDZ.TabStop = true;
            this.radioButtonDZ.Text = "带阻滤波";
            this.radioButtonDZ.UseVisualStyleBackColor = true;
            this.radioButtonDZ.CheckedChanged += new System.EventHandler(this.radioButtonDZ_CheckedChanged);
            // 
            // radioButtonDaiTong
            // 
            this.radioButtonDaiTong.AutoSize = true;
            this.radioButtonDaiTong.Location = new System.Drawing.Point(36, 264);
            this.radioButtonDaiTong.Name = "radioButtonDaiTong";
            this.radioButtonDaiTong.Size = new System.Drawing.Size(105, 22);
            this.radioButtonDaiTong.TabIndex = 2;
            this.radioButtonDaiTong.TabStop = true;
            this.radioButtonDaiTong.Text = "带通滤波";
            this.radioButtonDaiTong.UseVisualStyleBackColor = true;
            this.radioButtonDaiTong.CheckedChanged += new System.EventHandler(this.radioButtonDaiTong_CheckedChanged);
            // 
            // radioButtonGaoTong
            // 
            this.radioButtonGaoTong.AutoSize = true;
            this.radioButtonGaoTong.Location = new System.Drawing.Point(36, 309);
            this.radioButtonGaoTong.Name = "radioButtonGaoTong";
            this.radioButtonGaoTong.Size = new System.Drawing.Size(105, 22);
            this.radioButtonGaoTong.TabIndex = 3;
            this.radioButtonGaoTong.TabStop = true;
            this.radioButtonGaoTong.Text = "高通滤波";
            this.radioButtonGaoTong.UseVisualStyleBackColor = true;
            this.radioButtonGaoTong.CheckedChanged += new System.EventHandler(this.radioButtonGaoTong_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(256, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "掩码图预览";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(105, 434);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "低通掩码半径(%)";
            // 
            // radiosOuter
            // 
            this.radiosOuter.Location = new System.Drawing.Point(299, 432);
            this.radiosOuter.Name = "radiosOuter";
            this.radiosOuter.Size = new System.Drawing.Size(87, 28);
            this.radiosOuter.TabIndex = 6;
            this.radiosOuter.ValueChanged += new System.EventHandler(this.radiosOuter_ValueChanged);
            // 
            // radiosinner
            // 
            this.radiosinner.Location = new System.Drawing.Point(299, 477);
            this.radiosinner.Name = "radiosinner";
            this.radiosinner.Size = new System.Drawing.Size(87, 28);
            this.radiosinner.TabIndex = 7;
            this.radiosinner.ValueChanged += new System.EventHandler(this.radiosinner_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.textBoxSaveFilePath);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(36, 536);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(398, 98);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "图像输出";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(324, 30);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(60, 23);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "…";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // textBoxSaveFilePath
            // 
            this.textBoxSaveFilePath.Location = new System.Drawing.Point(98, 25);
            this.textBoxSaveFilePath.Name = "textBoxSaveFilePath";
            this.textBoxSaveFilePath.Size = new System.Drawing.Size(220, 28);
            this.textBoxSaveFilePath.TabIndex = 1;
            this.textBoxSaveFilePath.TextChanged += new System.EventHandler(this.textBoxSaveFilePath_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "保存路径";
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(345, 640);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 40);
            this.btncancel.TabIndex = 17;
            this.btncancel.Text = "取消";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(53, 640);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 40);
            this.btnOK.TabIndex = 16;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(138, 479);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 18);
            this.label3.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(103, 474);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 18);
            this.label6.TabIndex = 20;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // FrecomponentFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 812);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.radiosinner);
            this.Controls.Add(this.radiosOuter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.radioButtonGaoTong);
            this.Controls.Add(this.radioButtonDaiTong);
            this.Controls.Add(this.radioButtonDZ);
            this.Controls.Add(this.radioButtonDT);
            this.Name = "FrecomponentFilter";
            this.Text = "FrecomponentFilter";
            this.Load += new System.EventHandler(this.FrecomponentFilter_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FrecomponentFilter_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.radiosOuter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radiosinner)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButtonDT;
        private System.Windows.Forms.RadioButton radioButtonDZ;
        private System.Windows.Forms.RadioButton radioButtonDaiTong;
        private System.Windows.Forms.RadioButton radioButtonGaoTong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown radiosOuter;
        private System.Windows.Forms.NumericUpDown radiosinner;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox textBoxSaveFilePath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
    }
}