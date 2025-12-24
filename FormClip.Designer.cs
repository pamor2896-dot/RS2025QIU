namespace RSImage20225H {
    partial class FormClip {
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxXfrom = new System.Windows.Forms.TextBox();
            this.textBoxXto = new System.Windows.Forms.TextBox();
            this.textBoxYfrom = new System.Windows.Forms.TextBox();
            this.textBoxYto = new System.Windows.Forms.TextBox();
            this.空间范围 = new System.Windows.Forms.GroupBox();
            this.btnOverview = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.textBoxSaveFilePath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.空间范围.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "xfrom:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(196, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "yto:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "yfrom:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(196, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "xto:";
            // 
            // textBoxXfrom
            // 
            this.textBoxXfrom.Location = new System.Drawing.Point(78, 33);
            this.textBoxXfrom.Name = "textBoxXfrom";
            this.textBoxXfrom.Size = new System.Drawing.Size(100, 28);
            this.textBoxXfrom.TabIndex = 4;
            this.textBoxXfrom.TextChanged += new System.EventHandler(this.textBoxXfrom_TextChanged);
            // 
            // textBoxXto
            // 
            this.textBoxXto.Location = new System.Drawing.Point(247, 33);
            this.textBoxXto.Name = "textBoxXto";
            this.textBoxXto.Size = new System.Drawing.Size(100, 28);
            this.textBoxXto.TabIndex = 5;
            // 
            // textBoxYfrom
            // 
            this.textBoxYfrom.Location = new System.Drawing.Point(77, 126);
            this.textBoxYfrom.Name = "textBoxYfrom";
            this.textBoxYfrom.Size = new System.Drawing.Size(100, 28);
            this.textBoxYfrom.TabIndex = 6;
            // 
            // textBoxYto
            // 
            this.textBoxYto.Location = new System.Drawing.Point(247, 129);
            this.textBoxYto.Name = "textBoxYto";
            this.textBoxYto.Size = new System.Drawing.Size(100, 28);
            this.textBoxYto.TabIndex = 7;
            // 
            // 空间范围
            // 
            this.空间范围.Controls.Add(this.btnOverview);
            this.空间范围.Controls.Add(this.textBoxYto);
            this.空间范围.Controls.Add(this.label1);
            this.空间范围.Controls.Add(this.textBoxYfrom);
            this.空间范围.Controls.Add(this.label2);
            this.空间范围.Controls.Add(this.textBoxXto);
            this.空间范围.Controls.Add(this.label3);
            this.空间范围.Controls.Add(this.textBoxXfrom);
            this.空间范围.Controls.Add(this.label4);
            this.空间范围.ForeColor = System.Drawing.SystemColors.ControlText;
            this.空间范围.Location = new System.Drawing.Point(58, 33);
            this.空间范围.Name = "空间范围";
            this.空间范围.Size = new System.Drawing.Size(398, 235);
            this.空间范围.TabIndex = 8;
            this.空间范围.TabStop = false;
            this.空间范围.Text = "空间范围";
            // 
            // btnOverview
            // 
            this.btnOverview.Location = new System.Drawing.Point(309, 189);
            this.btnOverview.Name = "btnOverview";
            this.btnOverview.Size = new System.Drawing.Size(75, 40);
            this.btnOverview.TabIndex = 8;
            this.btnOverview.Text = "Image";
            this.btnOverview.UseVisualStyleBackColor = true;
            this.btnOverview.Click += new System.EventHandler(this.btnOverview_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnSelectAll);
            this.groupBox1.Controls.Add(this.listBox1);
            this.groupBox1.Location = new System.Drawing.Point(58, 296);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(398, 273);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "波段范围";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(309, 227);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 40);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "清空";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Location = new System.Drawing.Point(17, 227);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(75, 40);
            this.btnSelectAll.TabIndex = 9;
            this.btnSelectAll.Text = "全选";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 18;
            this.listBox1.Location = new System.Drawing.Point(12, 37);
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox1.Size = new System.Drawing.Size(372, 166);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.textBoxSaveFilePath);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(58, 598);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(398, 98);
            this.groupBox2.TabIndex = 10;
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
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(75, 702);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 40);
            this.btnOK.TabIndex = 11;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(367, 702);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 40);
            this.btncancel.TabIndex = 11;
            this.btncancel.Text = "取消";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // FormClip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(545, 763);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.空间范围);
            this.Name = "FormClip";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.空间范围.ResumeLayout(false);
            this.空间范围.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox textBoxXfrom;
        public System.Windows.Forms.TextBox textBoxXto;
        public System.Windows.Forms.TextBox textBoxYfrom;
        public System.Windows.Forms.TextBox textBoxYto;
        private System.Windows.Forms.GroupBox 空间范围;
        private System.Windows.Forms.Button btnOverview;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textBoxSaveFilePath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btncancel;
    }
}