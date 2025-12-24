namespace RSImage20225H {
    partial class FormSupervised_Classification {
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBoxRaster = new System.Windows.Forms.PictureBox();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.textBoxSaveFilePath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.textBoxThreshold = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnGetSilt = new System.Windows.Forms.Button();
            this.btnGetWater = new System.Windows.Forms.Button();
            this.btnGetGreenland = new System.Windows.Forms.Button();
            this.pictureBoxSilt = new System.Windows.Forms.PictureBox();
            this.pictureBoxWater = new System.Windows.Forms.PictureBox();
            this.pictureBoxGreenland = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button9 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRaster)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSilt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWater)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGreenland)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.pictureBoxRaster);
            this.panel1.Location = new System.Drawing.Point(1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(675, 869);
            this.panel1.TabIndex = 0;
            // 
            // pictureBoxRaster
            // 
            this.pictureBoxRaster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxRaster.Location = new System.Drawing.Point(0, 4);
            this.pictureBoxRaster.Name = "pictureBoxRaster";
            this.pictureBoxRaster.Size = new System.Drawing.Size(508, 588);
            this.pictureBoxRaster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBoxRaster.TabIndex = 0;
            this.pictureBoxRaster.TabStop = false;
            this.pictureBoxRaster.Click += new System.EventHandler(this.pictureBox1_Click);
            this.pictureBoxRaster.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBoxRaster_MouseDown);
            this.pictureBoxRaster.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBoxRaster_MouseMove);
            this.pictureBoxRaster.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBoxRaster_MouseUp);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(1093, 769);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(105, 40);
            this.btncancel.TabIndex = 17;
            this.btncancel.Text = "取消";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(687, 769);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(105, 40);
            this.btnOK.TabIndex = 16;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.textBoxSaveFilePath);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(687, 660);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(511, 103);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "图像输出";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(445, 30);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(60, 23);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "…";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // textBoxSaveFilePath
            // 
            this.textBoxSaveFilePath.Location = new System.Drawing.Point(162, 25);
            this.textBoxSaveFilePath.Name = "textBoxSaveFilePath";
            this.textBoxSaveFilePath.Size = new System.Drawing.Size(220, 28);
            this.textBoxSaveFilePath.TabIndex = 1;
            this.textBoxSaveFilePath.TextChanged += new System.EventHandler(this.textBoxSaveFilePath_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "保存路径";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.textBoxThreshold);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.btnGetSilt);
            this.tabPage1.Controls.Add(this.btnGetWater);
            this.tabPage1.Controls.Add(this.btnGetGreenland);
            this.tabPage1.Controls.Add(this.pictureBoxSilt);
            this.tabPage1.Controls.Add(this.pictureBoxWater);
            this.tabPage1.Controls.Add(this.pictureBoxGreenland);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 28);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(511, 609);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "最小距离";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // textBoxThreshold
            // 
            this.textBoxThreshold.Location = new System.Drawing.Point(94, 442);
            this.textBoxThreshold.Name = "textBoxThreshold";
            this.textBoxThreshold.Size = new System.Drawing.Size(142, 28);
            this.textBoxThreshold.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 442);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 9;
            this.label4.Text = "阈值：";
            // 
            // btnGetSilt
            // 
            this.btnGetSilt.Location = new System.Drawing.Point(310, 301);
            this.btnGetSilt.Name = "btnGetSilt";
            this.btnGetSilt.Size = new System.Drawing.Size(93, 28);
            this.btnGetSilt.TabIndex = 8;
            this.btnGetSilt.Text = "训练样本";
            this.btnGetSilt.UseVisualStyleBackColor = true;
            this.btnGetSilt.Click += new System.EventHandler(this.btnGetSilt_Click);
            // 
            // btnGetWater
            // 
            this.btnGetWater.Location = new System.Drawing.Point(310, 181);
            this.btnGetWater.Name = "btnGetWater";
            this.btnGetWater.Size = new System.Drawing.Size(93, 28);
            this.btnGetWater.TabIndex = 7;
            this.btnGetWater.Text = "训练样本";
            this.btnGetWater.UseVisualStyleBackColor = true;
            this.btnGetWater.Click += new System.EventHandler(this.btnGetWater_Click);
            // 
            // btnGetGreenland
            // 
            this.btnGetGreenland.Location = new System.Drawing.Point(310, 64);
            this.btnGetGreenland.Name = "btnGetGreenland";
            this.btnGetGreenland.Size = new System.Drawing.Size(93, 28);
            this.btnGetGreenland.TabIndex = 6;
            this.btnGetGreenland.Text = "训练样本";
            this.btnGetGreenland.UseVisualStyleBackColor = true;
            this.btnGetGreenland.Click += new System.EventHandler(this.btnGetGreenland_Click);
            // 
            // pictureBoxSilt
            // 
            this.pictureBoxSilt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxSilt.Location = new System.Drawing.Point(94, 271);
            this.pictureBoxSilt.Name = "pictureBoxSilt";
            this.pictureBoxSilt.Size = new System.Drawing.Size(142, 76);
            this.pictureBoxSilt.TabIndex = 5;
            this.pictureBoxSilt.TabStop = false;
            // 
            // pictureBoxWater
            // 
            this.pictureBoxWater.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxWater.Location = new System.Drawing.Point(94, 156);
            this.pictureBoxWater.Name = "pictureBoxWater";
            this.pictureBoxWater.Size = new System.Drawing.Size(142, 76);
            this.pictureBoxWater.TabIndex = 4;
            this.pictureBoxWater.TabStop = false;
            // 
            // pictureBoxGreenland
            // 
            this.pictureBoxGreenland.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxGreenland.Location = new System.Drawing.Point(94, 44);
            this.pictureBoxGreenland.Name = "pictureBoxGreenland";
            this.pictureBoxGreenland.Size = new System.Drawing.Size(142, 76);
            this.pictureBoxGreenland.TabIndex = 3;
            this.pictureBoxGreenland.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "淤泥：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "水体：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "绿地：";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(683, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(519, 641);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.textBox3);
            this.tabPage4.Controls.Add(this.label12);
            this.tabPage4.Controls.Add(this.button9);
            this.tabPage4.Controls.Add(this.button7);
            this.tabPage4.Controls.Add(this.button8);
            this.tabPage4.Controls.Add(this.pictureBox10);
            this.tabPage4.Controls.Add(this.pictureBox8);
            this.tabPage4.Controls.Add(this.pictureBox9);
            this.tabPage4.Controls.Add(this.label13);
            this.tabPage4.Controls.Add(this.label10);
            this.tabPage4.Controls.Add(this.label11);
            this.tabPage4.Location = new System.Drawing.Point(4, 28);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(511, 609);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "最大似然";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(94, 432);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(142, 28);
            this.textBox3.TabIndex = 10;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(37, 442);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 18);
            this.label12.TabIndex = 9;
            this.label12.Text = "阈值：";
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(310, 301);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(93, 28);
            this.button9.TabIndex = 8;
            this.button9.Text = "训练样本";
            this.button9.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(310, 181);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(93, 28);
            this.button7.TabIndex = 7;
            this.button7.Text = "训练样本";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(310, 64);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(93, 28);
            this.button8.TabIndex = 6;
            this.button8.Text = "训练样本";
            this.button8.UseVisualStyleBackColor = true;
            // 
            // pictureBox10
            // 
            this.pictureBox10.Location = new System.Drawing.Point(94, 271);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(142, 76);
            this.pictureBox10.TabIndex = 5;
            this.pictureBox10.TabStop = false;
            // 
            // pictureBox8
            // 
            this.pictureBox8.Location = new System.Drawing.Point(94, 156);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(142, 76);
            this.pictureBox8.TabIndex = 4;
            this.pictureBox8.TabStop = false;
            // 
            // pictureBox9
            // 
            this.pictureBox9.Location = new System.Drawing.Point(94, 34);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Size = new System.Drawing.Size(142, 76);
            this.pictureBox9.TabIndex = 3;
            this.pictureBox9.TabStop = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(37, 244);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(62, 18);
            this.label13.TabIndex = 2;
            this.label13.Text = "淤泥：";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(37, 124);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 18);
            this.label10.TabIndex = 1;
            this.label10.Text = "水体：";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(37, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 18);
            this.label11.TabIndex = 0;
            this.label11.Text = "绿地：";
            // 
            // FormSupervised_Classification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1231, 878);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel1);
            this.Name = "FormSupervised_Classification";
            this.Text = "监督分类";
            this.Load += new System.EventHandler(this.FormSupervised_Classification_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRaster)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSilt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxWater)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGreenland)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBoxRaster;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox textBoxSaveFilePath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnGetSilt;
        private System.Windows.Forms.Button btnGetWater;
        private System.Windows.Forms.Button btnGetGreenland;
        private System.Windows.Forms.PictureBox pictureBoxSilt;
        private System.Windows.Forms.PictureBox pictureBoxWater;
        private System.Windows.Forms.PictureBox pictureBoxGreenland;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxThreshold;
    }
}