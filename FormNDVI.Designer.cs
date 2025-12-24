namespace RSImage20225H {
    partial class FormNDVI {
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
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxR = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxThreshold = new System.Windows.Forms.TextBox();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.buttonSavefilepath = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxSavefilepath = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBoxNIR = new System.Windows.Forms.ComboBox();
            this.textBoxBackground = new System.Windows.Forms.TextBox();
            this.labelBackground = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(57, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 18);
            this.label2.TabIndex = 7;
            this.label2.Text = "R:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // comboBoxR
            // 
            this.comboBoxR.FormattingEnabled = true;
            this.comboBoxR.Location = new System.Drawing.Point(89, 37);
            this.comboBoxR.Name = "comboBoxR";
            this.comboBoxR.Size = new System.Drawing.Size(106, 26);
            this.comboBoxR.TabIndex = 6;
            this.comboBoxR.SelectedIndexChanged += new System.EventHandler(this.comboBoxR_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 18);
            this.label1.TabIndex = 8;
            this.label1.Text = "阈值：";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBoxThreshold
            // 
            this.textBoxThreshold.Location = new System.Drawing.Point(109, 80);
            this.textBoxThreshold.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxThreshold.Name = "textBoxThreshold";
            this.textBoxThreshold.Size = new System.Drawing.Size(106, 28);
            this.textBoxThreshold.TabIndex = 44;
            this.textBoxThreshold.Text = "0.2";
            this.textBoxThreshold.TextChanged += new System.EventHandler(this.textBoxThreshold_TextChanged);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(307, 220);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 40);
            this.btncancel.TabIndex = 49;
            this.btncancel.Text = "取消";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(60, 220);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 40);
            this.btnOK.TabIndex = 48;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // buttonSavefilepath
            // 
            this.buttonSavefilepath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonSavefilepath.Location = new System.Drawing.Point(369, 160);
            this.buttonSavefilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonSavefilepath.Name = "buttonSavefilepath";
            this.buttonSavefilepath.Size = new System.Drawing.Size(56, 28);
            this.buttonSavefilepath.TabIndex = 47;
            this.buttonSavefilepath.Text = "...";
            this.buttonSavefilepath.UseVisualStyleBackColor = true;
            this.buttonSavefilepath.Click += new System.EventHandler(this.buttonSavefilepath_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(32, 160);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 22);
            this.label4.TabIndex = 46;
            this.label4.Text = "保存:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // textBoxSavefilepath
            // 
            this.textBoxSavefilepath.Location = new System.Drawing.Point(89, 160);
            this.textBoxSavefilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxSavefilepath.Name = "textBoxSavefilepath";
            this.textBoxSavefilepath.Size = new System.Drawing.Size(255, 28);
            this.textBoxSavefilepath.TabIndex = 45;
            this.textBoxSavefilepath.TextChanged += new System.EventHandler(this.textBoxSavefilepath_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(224, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "NIR:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // comboBoxNIR
            // 
            this.comboBoxNIR.FormattingEnabled = true;
            this.comboBoxNIR.Location = new System.Drawing.Point(274, 34);
            this.comboBoxNIR.Name = "comboBoxNIR";
            this.comboBoxNIR.Size = new System.Drawing.Size(106, 26);
            this.comboBoxNIR.TabIndex = 4;
            this.comboBoxNIR.SelectedIndexChanged += new System.EventHandler(this.comboBoxNIR_SelectedIndexChanged);
            // 
            // textBoxBackground
            // 
            this.textBoxBackground.Location = new System.Drawing.Point(276, 83);
            this.textBoxBackground.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxBackground.Name = "textBoxBackground";
            this.textBoxBackground.Size = new System.Drawing.Size(106, 28);
            this.textBoxBackground.TabIndex = 51;
            this.textBoxBackground.Text = "255";
            this.textBoxBackground.TextChanged += new System.EventHandler(this.textBoxBackground_TextChanged);
            // 
            // labelBackground
            // 
            this.labelBackground.AutoSize = true;
            this.labelBackground.Location = new System.Drawing.Point(224, 86);
            this.labelBackground.Name = "labelBackground";
            this.labelBackground.Size = new System.Drawing.Size(62, 18);
            this.labelBackground.TabIndex = 50;
            this.labelBackground.Text = "背景：";
            this.labelBackground.Click += new System.EventHandler(this.labelBackground_Click);
            // 
            // FormNDVI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 463);
            this.Controls.Add(this.textBoxBackground);
            this.Controls.Add(this.labelBackground);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.buttonSavefilepath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxSavefilepath);
            this.Controls.Add(this.textBoxThreshold);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxR);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBoxNIR);
            this.Name = "FormNDVI";
            this.Text = "FormNDVI";
            this.Load += new System.EventHandler(this.FormNDVI_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxThreshold;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button buttonSavefilepath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxSavefilepath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBoxNIR;
        private System.Windows.Forms.TextBox textBoxBackground;
        private System.Windows.Forms.Label labelBackground;
    }
}