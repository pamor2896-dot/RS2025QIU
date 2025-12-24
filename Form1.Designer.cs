namespace RSImage20225H {
    partial class Form1 {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.labelWidth = new System.Windows.Forms.Label();
            this.labelHeight = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelProgress = new System.Windows.Forms.Label();
            this.btnShowImage = new System.Windows.Forms.Button();
            this.radioButtonRGB = new System.Windows.Forms.RadioButton();
            this.radioButtonGray = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxB = new System.Windows.Forms.ComboBox();
            this.comboBoxG = new System.Windows.Forms.ComboBox();
            this.comboBoxR = new System.Windows.Forms.ComboBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripSplitButton2 = new System.Windows.Forms.ToolStripSplitButton();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
            this.ToolStripMenuItemHistogram = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemBalance = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSplitButton3 = new System.Windows.Forms.ToolStripSplitButton();
            this.spatialfilterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSplitButton4 = new System.Windows.Forms.ToolStripSplitButton();
            this.ToolStripMenuItemComponentFilter = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemDirectionFilter_Click = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSplitButton5 = new System.Windows.Forms.ToolStripSplitButton();
            this.JDFLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kMEANSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSplitButtonInformationextraction = new System.Windows.Forms.ToolStripSplitButton();
            this.nDVIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nDWIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.nDBIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(36, 18);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(119, 73);
            this.btnLoadImage.TabIndex = 0;
            this.btnLoadImage.Text = "加载影像";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // labelWidth
            // 
            this.labelWidth.AutoSize = true;
            this.labelWidth.Location = new System.Drawing.Point(33, 110);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Size = new System.Drawing.Size(44, 18);
            this.labelWidth.TabIndex = 1;
            this.labelWidth.Text = "宽：";
            // 
            // labelHeight
            // 
            this.labelHeight.AutoSize = true;
            this.labelHeight.Location = new System.Drawing.Point(111, 110);
            this.labelHeight.Name = "labelHeight";
            this.labelHeight.Size = new System.Drawing.Size(44, 18);
            this.labelHeight.TabIndex = 2;
            this.labelHeight.Text = "高：";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelProgress);
            this.panel1.Controls.Add(this.btnShowImage);
            this.panel1.Controls.Add(this.radioButtonRGB);
            this.panel1.Controls.Add(this.radioButtonGray);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.btnLoadImage);
            this.panel1.Controls.Add(this.labelWidth);
            this.panel1.Controls.Add(this.labelHeight);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 33);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(199, 628);
            this.panel1.TabIndex = 4;
            // 
            // labelProgress
            // 
            this.labelProgress.AutoSize = true;
            this.labelProgress.Location = new System.Drawing.Point(-3, 503);
            this.labelProgress.Name = "labelProgress";
            this.labelProgress.Size = new System.Drawing.Size(62, 18);
            this.labelProgress.TabIndex = 8;
            this.labelProgress.Text = "进度条";
            // 
            // btnShowImage
            // 
            this.btnShowImage.Location = new System.Drawing.Point(47, 356);
            this.btnShowImage.Name = "btnShowImage";
            this.btnShowImage.Size = new System.Drawing.Size(119, 38);
            this.btnShowImage.TabIndex = 6;
            this.btnShowImage.Text = "显示图像";
            this.btnShowImage.UseVisualStyleBackColor = true;
            this.btnShowImage.Click += new System.EventHandler(this.button1_Click);
            // 
            // radioButtonRGB
            // 
            this.radioButtonRGB.AutoSize = true;
            this.radioButtonRGB.Location = new System.Drawing.Point(112, 311);
            this.radioButtonRGB.Name = "radioButtonRGB";
            this.radioButtonRGB.Size = new System.Drawing.Size(87, 22);
            this.radioButtonRGB.TabIndex = 5;
            this.radioButtonRGB.Text = "彩色图";
            this.radioButtonRGB.UseVisualStyleBackColor = true;
            this.radioButtonRGB.CheckedChanged += new System.EventHandler(this.radioButtonRGB_CheckedChanged);
            // 
            // radioButtonGray
            // 
            this.radioButtonGray.AutoSize = true;
            this.radioButtonGray.Location = new System.Drawing.Point(14, 311);
            this.radioButtonGray.Name = "radioButtonGray";
            this.radioButtonGray.Size = new System.Drawing.Size(87, 22);
            this.radioButtonGray.TabIndex = 4;
            this.radioButtonGray.Text = "灰度图";
            this.radioButtonGray.UseVisualStyleBackColor = true;
            this.radioButtonGray.CheckedChanged += new System.EventHandler(this.radioButtonGray_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBoxB);
            this.groupBox1.Controls.Add(this.comboBoxG);
            this.groupBox1.Controls.Add(this.comboBoxR);
            this.groupBox1.Location = new System.Drawing.Point(14, 146);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(168, 159);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "波段列表";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "B:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "G:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "R:";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // comboBoxB
            // 
            this.comboBoxB.FormattingEnabled = true;
            this.comboBoxB.Location = new System.Drawing.Point(46, 90);
            this.comboBoxB.Name = "comboBoxB";
            this.comboBoxB.Size = new System.Drawing.Size(106, 26);
            this.comboBoxB.TabIndex = 2;
            this.comboBoxB.SelectedIndexChanged += new System.EventHandler(this.comboBoxB_SelectedIndexChanged);
            // 
            // comboBoxG
            // 
            this.comboBoxG.FormattingEnabled = true;
            this.comboBoxG.Location = new System.Drawing.Point(46, 58);
            this.comboBoxG.Name = "comboBoxG";
            this.comboBoxG.Size = new System.Drawing.Size(106, 26);
            this.comboBoxG.TabIndex = 1;
            this.comboBoxG.SelectedIndexChanged += new System.EventHandler(this.comboBoxG_SelectedIndexChanged);
            // 
            // comboBoxR
            // 
            this.comboBoxR.FormattingEnabled = true;
            this.comboBoxR.Location = new System.Drawing.Point(46, 26);
            this.comboBoxR.Name = "comboBoxR";
            this.comboBoxR.Size = new System.Drawing.Size(106, 26);
            this.comboBoxR.TabIndex = 0;
            this.comboBoxR.SelectedIndexChanged += new System.EventHandler(this.comboBoxR_SelectedIndexChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSplitButton2,
            this.toolStripSplitButton1,
            this.toolStripSplitButton3,
            this.toolStripSplitButton4,
            this.toolStripSplitButton5,
            this.toolStripSplitButtonInformationextraction});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1178, 33);
            this.toolStrip1.TabIndex = 5;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripSplitButton2
            // 
            this.toolStripSplitButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem2});
            this.toolStripSplitButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton2.Image")));
            this.toolStripSplitButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton2.Name = "toolStripSplitButton2";
            this.toolStripSplitButton2.Size = new System.Drawing.Size(127, 28);
            this.toolStripSplitButton2.Text = "基本操作";
            this.toolStripSplitButton2.ButtonClick += new System.EventHandler(this.toolStripSplitButton2_ButtonClick);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(146, 34);
            this.toolStripMenuItem1.Text = "裁剪";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.ToolStripMenuItemClip_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(146, 34);
            this.toolStripMenuItem2.Text = "旋转";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.ToolStripMenuItemRotate_Click);
            // 
            // toolStripSplitButton1
            // 
            this.toolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemHistogram,
            this.ToolStripMenuItemBalance});
            this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
            this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton1.Name = "toolStripSplitButton1";
            this.toolStripSplitButton1.Size = new System.Drawing.Size(109, 28);
            this.toolStripSplitButton1.Text = "直方图";
            this.toolStripSplitButton1.ButtonClick += new System.EventHandler(this.toolStripSplitButton1_ButtonClick);
            // 
            // ToolStripMenuItemHistogram
            // 
            this.ToolStripMenuItemHistogram.Name = "ToolStripMenuItemHistogram";
            this.ToolStripMenuItemHistogram.Size = new System.Drawing.Size(218, 34);
            this.ToolStripMenuItemHistogram.Text = "直方图统计";
            this.ToolStripMenuItemHistogram.Click += new System.EventHandler(this.ToolStripMenuItemHistogram_Click);
            // 
            // ToolStripMenuItemBalance
            // 
            this.ToolStripMenuItemBalance.Name = "ToolStripMenuItemBalance";
            this.ToolStripMenuItemBalance.Size = new System.Drawing.Size(218, 34);
            this.ToolStripMenuItemBalance.Text = "直方图均衡化";
            this.ToolStripMenuItemBalance.Click += new System.EventHandler(this.ToolStripMenuItemBalance_Click);
            // 
            // toolStripSplitButton3
            // 
            this.toolStripSplitButton3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.spatialfilterToolStripMenuItem});
            this.toolStripSplitButton3.Image = global::RSImage20225H.Properties.Resources.enhence;
            this.toolStripSplitButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton3.Name = "toolStripSplitButton3";
            this.toolStripSplitButton3.Size = new System.Drawing.Size(91, 28);
            this.toolStripSplitButton3.Text = "滤波";
            this.toolStripSplitButton3.ButtonClick += new System.EventHandler(this.toolStripSplitButton3_ButtonClick);
            // 
            // spatialfilterToolStripMenuItem
            // 
            this.spatialfilterToolStripMenuItem.Name = "spatialfilterToolStripMenuItem";
            this.spatialfilterToolStripMenuItem.Size = new System.Drawing.Size(200, 34);
            this.spatialfilterToolStripMenuItem.Text = "空间域滤波";
            this.spatialfilterToolStripMenuItem.Click += new System.EventHandler(this.spatialfilterToolStripMenuItem_Click);
            // 
            // toolStripSplitButton4
            // 
            this.toolStripSplitButton4.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemComponentFilter,
            this.ToolStripMenuItemDirectionFilter_Click});
            this.toolStripSplitButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton4.Image")));
            this.toolStripSplitButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton4.Name = "toolStripSplitButton4";
            this.toolStripSplitButton4.Size = new System.Drawing.Size(127, 28);
            this.toolStripSplitButton4.Text = "图像变换";
            // 
            // ToolStripMenuItemComponentFilter
            // 
            this.ToolStripMenuItemComponentFilter.Name = "ToolStripMenuItemComponentFilter";
            this.ToolStripMenuItemComponentFilter.Size = new System.Drawing.Size(236, 34);
            this.ToolStripMenuItemComponentFilter.Text = "频率域成分滤波";
            this.ToolStripMenuItemComponentFilter.Click += new System.EventHandler(this.ToolStripMenuItemComponentFilter_Click);
            // 
            // ToolStripMenuItemDirectionFilter_Click
            // 
            this.ToolStripMenuItemDirectionFilter_Click.Name = "ToolStripMenuItemDirectionFilter_Click";
            this.ToolStripMenuItemDirectionFilter_Click.Size = new System.Drawing.Size(236, 34);
            this.ToolStripMenuItemDirectionFilter_Click.Text = "频率域方位滤波";
            this.ToolStripMenuItemDirectionFilter_Click.Click += new System.EventHandler(this.ToolStripMenuItem_Click);
            // 
            // toolStripSplitButton5
            // 
            this.toolStripSplitButton5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.JDFLToolStripMenuItem,
            this.kMEANSToolStripMenuItem});
            this.toolStripSplitButton5.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton5.Image")));
            this.toolStripSplitButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton5.Name = "toolStripSplitButton5";
            this.toolStripSplitButton5.Size = new System.Drawing.Size(127, 28);
            this.toolStripSplitButton5.Text = "图像分类";
            // 
            // JDFLToolStripMenuItem
            // 
            this.JDFLToolStripMenuItem.Name = "JDFLToolStripMenuItem";
            this.JDFLToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.JDFLToolStripMenuItem.Text = "最小距离监督分类";
            this.JDFLToolStripMenuItem.Click += new System.EventHandler(this.JDFLToolStripMenuItem_Click);
            // 
            // kMEANSToolStripMenuItem
            // 
            this.kMEANSToolStripMenuItem.Name = "kMEANSToolStripMenuItem";
            this.kMEANSToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.kMEANSToolStripMenuItem.Text = "KMEANS非监督分类";
            this.kMEANSToolStripMenuItem.Click += new System.EventHandler(this.kMEANSToolStripMenuItem_Click);
            // 
            // toolStripSplitButtonInformationextraction
            // 
            this.toolStripSplitButtonInformationextraction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nDVIToolStripMenuItem,
            this.nDWIToolStripMenuItem,
            this.nDBIToolStripMenuItem});
            this.toolStripSplitButtonInformationextraction.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButtonInformationextraction.Image")));
            this.toolStripSplitButtonInformationextraction.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButtonInformationextraction.Name = "toolStripSplitButtonInformationextraction";
            this.toolStripSplitButtonInformationextraction.Size = new System.Drawing.Size(127, 28);
            this.toolStripSplitButtonInformationextraction.Text = "信息提取";
            this.toolStripSplitButtonInformationextraction.ButtonClick += new System.EventHandler(this.toolStripSplitButtonInformationextraction_ButtonClick);
            // 
            // nDVIToolStripMenuItem
            // 
            this.nDVIToolStripMenuItem.Name = "nDVIToolStripMenuItem";
            this.nDVIToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.nDVIToolStripMenuItem.Text = "NDVI";
            this.nDVIToolStripMenuItem.Click += new System.EventHandler(this.nDVIToolStripMenuItem_Click);
            // 
            // nDWIToolStripMenuItem
            // 
            this.nDWIToolStripMenuItem.Name = "nDWIToolStripMenuItem";
            this.nDWIToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.nDWIToolStripMenuItem.Text = "NDWI";
            this.nDWIToolStripMenuItem.Click += new System.EventHandler(this.nDWIToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripProgressBar1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 661);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1178, 28);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.statusStrip1_ItemClicked);
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(200, 20);
            this.toolStripProgressBar1.Click += new System.EventHandler(this.toolStripProgressBar1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(199, 33);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(979, 628);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // nDBIToolStripMenuItem
            // 
            this.nDBIToolStripMenuItem.Name = "nDBIToolStripMenuItem";
            this.nDBIToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.nDBIToolStripMenuItem.Text = "NDBI";
            this.nDBIToolStripMenuItem.Click += new System.EventHandler(this.nDBIToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 689);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.Label labelHeight;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBoxB;
        private System.Windows.Forms.ComboBox comboBoxG;
        private System.Windows.Forms.ComboBox comboBoxR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButtonGray;
        private System.Windows.Forms.Button btnShowImage;
        private System.Windows.Forms.RadioButton radioButtonRGB;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.StatusStrip statusStrip1;
        public System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemHistogram;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemBalance;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton3;
        private System.Windows.Forms.ToolStripMenuItem spatialfilterToolStripMenuItem;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton4;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemComponentFilter;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemDirectionFilter_Click;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton5;
        private System.Windows.Forms.ToolStripMenuItem JDFLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kMEANSToolStripMenuItem;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButtonInformationextraction;
        private System.Windows.Forms.ToolStripMenuItem nDVIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nDWIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nDBIToolStripMenuItem;
    }
}

