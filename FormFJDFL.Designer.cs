namespace RSImage20225H {
    partial class FormFJDFL {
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
            this.btnOpenfilepath = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxOpenfilepath = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtNClasses = new System.Windows.Forms.TextBox();
            this.textBoxChangehold = new System.Windows.Forms.TextBox();
            this.textBoxIterations = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.buttonSavefilepath = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxSavefilepath = new System.Windows.Forms.TextBox();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnOpenfilepath
            // 
            this.btnOpenfilepath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenfilepath.Location = new System.Drawing.Point(434, 47);
            this.btnOpenfilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnOpenfilepath.Name = "btnOpenfilepath";
            this.btnOpenfilepath.Size = new System.Drawing.Size(56, 28);
            this.btnOpenfilepath.TabIndex = 38;
            this.btnOpenfilepath.Text = "...";
            this.btnOpenfilepath.UseVisualStyleBackColor = true;
            this.btnOpenfilepath.Click += new System.EventHandler(this.btnOpenfilepath_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(60, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 22);
            this.label4.TabIndex = 37;
            this.label4.Text = "打开：";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // textBoxOpenfilepath
            // 
            this.textBoxOpenfilepath.Location = new System.Drawing.Point(122, 47);
            this.textBoxOpenfilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxOpenfilepath.Name = "textBoxOpenfilepath";
            this.textBoxOpenfilepath.Size = new System.Drawing.Size(304, 28);
            this.textBoxOpenfilepath.TabIndex = 36;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(64, 99);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(413, 341);
            this.tabControl1.TabIndex = 39;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txtNClasses);
            this.tabPage1.Controls.Add(this.textBoxChangehold);
            this.tabPage1.Controls.Add(this.textBoxIterations);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Location = new System.Drawing.Point(4, 28);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(405, 309);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "K-Means";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtNClasses
            // 
            this.txtNClasses.Location = new System.Drawing.Point(130, 16);
            this.txtNClasses.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNClasses.Name = "txtNClasses";
            this.txtNClasses.Size = new System.Drawing.Size(239, 28);
            this.txtNClasses.TabIndex = 45;
            // 
            // textBoxChangehold
            // 
            this.textBoxChangehold.Location = new System.Drawing.Point(130, 73);
            this.textBoxChangehold.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxChangehold.Name = "textBoxChangehold";
            this.textBoxChangehold.Size = new System.Drawing.Size(239, 28);
            this.textBoxChangehold.TabIndex = 44;
            // 
            // textBoxIterations
            // 
            this.textBoxIterations.Location = new System.Drawing.Point(130, 128);
            this.textBoxIterations.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxIterations.Name = "textBoxIterations";
            this.textBoxIterations.Size = new System.Drawing.Size(239, 28);
            this.textBoxIterations.TabIndex = 43;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 18);
            this.label5.TabIndex = 2;
            this.label5.Text = "最大迭代数：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Location = new System.Drawing.Point(26, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "变化阈值：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "初始类别数：";
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 28);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(405, 309);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ISODATA";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // buttonSavefilepath
            // 
            this.buttonSavefilepath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonSavefilepath.Location = new System.Drawing.Point(434, 496);
            this.buttonSavefilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonSavefilepath.Name = "buttonSavefilepath";
            this.buttonSavefilepath.Size = new System.Drawing.Size(56, 28);
            this.buttonSavefilepath.TabIndex = 42;
            this.buttonSavefilepath.Text = "...";
            this.buttonSavefilepath.UseVisualStyleBackColor = true;
            this.buttonSavefilepath.Click += new System.EventHandler(this.buttonSavefilepath_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(60, 500);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 22);
            this.label1.TabIndex = 41;
            this.label1.Text = "保存:";
            // 
            // textBoxSavefilepath
            // 
            this.textBoxSavefilepath.Location = new System.Drawing.Point(122, 496);
            this.textBoxSavefilepath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBoxSavefilepath.Name = "textBoxSavefilepath";
            this.textBoxSavefilepath.Size = new System.Drawing.Size(304, 28);
            this.textBoxSavefilepath.TabIndex = 40;
            this.textBoxSavefilepath.TextChanged += new System.EventHandler(this.textBoxSavefilepath_TextChanged);
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(387, 558);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 40);
            this.btncancel.TabIndex = 44;
            this.btncancel.Text = "取消";
            this.btncancel.UseVisualStyleBackColor = true;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(64, 558);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 40);
            this.btnOK.TabIndex = 43;
            this.btnOK.Text = "确定";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // FormFJDFL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(563, 712);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.buttonSavefilepath);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxSavefilepath);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnOpenfilepath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxOpenfilepath);
            this.Name = "FormFJDFL";
            this.Text = "FormFJDFL";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOpenfilepath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxOpenfilepath;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtNClasses;
        private System.Windows.Forms.TextBox textBoxChangehold;
        private System.Windows.Forms.TextBox textBoxIterations;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button buttonSavefilepath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxSavefilepath;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnOK;
    }
}