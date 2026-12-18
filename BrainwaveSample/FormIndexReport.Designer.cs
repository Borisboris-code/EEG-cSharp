namespace FirstChart
{
    partial class FormIndexReport_Taitung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormIndexReport_Taitung));
            this.textBoxTestItem = new System.Windows.Forms.TextBox();
            this.labelTestItem = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxAge = new System.Windows.Forms.TextBox();
            this.labelAge = new System.Windows.Forms.Label();
            this.checkBox_Male = new System.Windows.Forms.CheckBox();
            this.checkBox_Female = new System.Windows.Forms.CheckBox();
            this.label_Date = new System.Windows.Forms.Label();
            this.chartLine = new System.Windows.Forms.Integration.ElementHost();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnShow = new System.Windows.Forms.Button();
            this.chartSleepQuality = new System.Windows.Forms.Integration.ElementHost();
            this.chartFatigue = new System.Windows.Forms.Integration.ElementHost();
            this.chartPressure = new System.Windows.Forms.Integration.ElementHost();
            this.chartAtt = new System.Windows.Forms.Integration.ElementHost();
            this.chartMeditation = new System.Windows.Forms.Integration.ElementHost();
            this.labPressure = new System.Windows.Forms.Label();
            this.labAtt = new System.Windows.Forms.Label();
            this.label_SleepQuality = new System.Windows.Forms.Label();
            this.label_Meditation = new System.Windows.Forms.Label();
            this.label_Fatigue = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.checkBox_Adult = new System.Windows.Forms.CheckBox();
            this.checkBox_Children = new System.Windows.Forms.CheckBox();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.viewerAtt = new ChartDirector.WinChartViewer();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewerAtt)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxTestItem
            // 
            this.textBoxTestItem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxTestItem.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBoxTestItem.Location = new System.Drawing.Point(966, 312);
            this.textBoxTestItem.Name = "textBoxTestItem";
            this.textBoxTestItem.Size = new System.Drawing.Size(180, 27);
            this.textBoxTestItem.TabIndex = 23;
            // 
            // labelTestItem
            // 
            this.labelTestItem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTestItem.AutoSize = true;
            this.labelTestItem.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelTestItem.Location = new System.Drawing.Point(963, 289);
            this.labelTestItem.Name = "labelTestItem";
            this.labelTestItem.Size = new System.Drawing.Size(72, 16);
            this.labelTestItem.TabIndex = 22;
            this.labelTestItem.Text = "測試項目";
            // 
            // textBoxName
            // 
            this.textBoxName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxName.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBoxName.Location = new System.Drawing.Point(966, 251);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(180, 27);
            this.textBoxName.TabIndex = 21;
            // 
            // labelName
            // 
            this.labelName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelName.Location = new System.Drawing.Point(963, 226);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(40, 16);
            this.labelName.TabIndex = 20;
            this.labelName.Text = "姓名";
            // 
            // textBoxAge
            // 
            this.textBoxAge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAge.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.textBoxAge.Location = new System.Drawing.Point(1018, 188);
            this.textBoxAge.Name = "textBoxAge";
            this.textBoxAge.Size = new System.Drawing.Size(128, 27);
            this.textBoxAge.TabIndex = 19;
            // 
            // labelAge
            // 
            this.labelAge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAge.AutoSize = true;
            this.labelAge.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelAge.Location = new System.Drawing.Point(962, 192);
            this.labelAge.Name = "labelAge";
            this.labelAge.Size = new System.Drawing.Size(40, 16);
            this.labelAge.TabIndex = 18;
            this.labelAge.Text = "年齡";
            // 
            // checkBox_Male
            // 
            this.checkBox_Male.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox_Male.AutoSize = true;
            this.checkBox_Male.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Male.Location = new System.Drawing.Point(1078, 157);
            this.checkBox_Male.Name = "checkBox_Male";
            this.checkBox_Male.Size = new System.Drawing.Size(43, 20);
            this.checkBox_Male.TabIndex = 17;
            this.checkBox_Male.Text = "男";
            this.checkBox_Male.UseVisualStyleBackColor = true;
            this.checkBox_Male.Click += new System.EventHandler(this.checkBox_Male_Click);
            // 
            // checkBox_Female
            // 
            this.checkBox_Female.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox_Female.AutoSize = true;
            this.checkBox_Female.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Female.Location = new System.Drawing.Point(966, 157);
            this.checkBox_Female.Name = "checkBox_Female";
            this.checkBox_Female.Size = new System.Drawing.Size(43, 20);
            this.checkBox_Female.TabIndex = 16;
            this.checkBox_Female.Text = "女";
            this.checkBox_Female.UseVisualStyleBackColor = true;
            this.checkBox_Female.Click += new System.EventHandler(this.checkBox_Female_Click);
            // 
            // label_Date
            // 
            this.label_Date.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_Date.AutoSize = true;
            this.label_Date.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Date.Location = new System.Drawing.Point(963, 122);
            this.label_Date.Name = "label_Date";
            this.label_Date.Size = new System.Drawing.Size(56, 16);
            this.label_Date.TabIndex = 15;
            this.label_Date.Text = "日期：";
            // 
            // chartLine
            // 
            this.chartLine.Location = new System.Drawing.Point(18, 10);
            this.chartLine.Name = "chartLine";
            this.chartLine.Size = new System.Drawing.Size(903, 384);
            this.chartLine.TabIndex = 40;
            this.chartLine.Text = "elementHost1";
            this.chartLine.Child = null;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPrint.BackgroundImage")));
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.Location = new System.Drawing.Point(966, 544);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(180, 52);
            this.btnPrint.TabIndex = 41;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(966, 481);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 52);
            this.btnSave.TabIndex = 42;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnShow
            // 
            this.btnShow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnShow.BackColor = System.Drawing.Color.Transparent;
            this.btnShow.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnShow.BackgroundImage")));
            this.btnShow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnShow.Location = new System.Drawing.Point(966, 418);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(180, 52);
            this.btnShow.TabIndex = 56;
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnAnalyzingReport_Click);
            // 
            // chartSleepQuality
            // 
            this.chartSleepQuality.Location = new System.Drawing.Point(770, 446);
            this.chartSleepQuality.Name = "chartSleepQuality";
            this.chartSleepQuality.Size = new System.Drawing.Size(150, 150);
            this.chartSleepQuality.TabIndex = 71;
            this.chartSleepQuality.Child = null;
            // 
            // chartFatigue
            // 
            this.chartFatigue.Location = new System.Drawing.Point(582, 446);
            this.chartFatigue.Name = "chartFatigue";
            this.chartFatigue.Size = new System.Drawing.Size(150, 150);
            this.chartFatigue.TabIndex = 72;
            this.chartFatigue.ChildChanged += new System.EventHandler<System.Windows.Forms.Integration.ChildChangedEventArgs>(this.chartFatigue_ChildChanged);
            this.chartFatigue.Child = null;
            // 
            // chartPressure
            // 
            this.chartPressure.Location = new System.Drawing.Point(394, 446);
            this.chartPressure.Name = "chartPressure";
            this.chartPressure.Size = new System.Drawing.Size(150, 150);
            this.chartPressure.TabIndex = 63;
            this.chartPressure.Child = null;
            // 
            // chartAtt
            // 
            this.chartAtt.Location = new System.Drawing.Point(18, 446);
            this.chartAtt.Name = "chartAtt";
            this.chartAtt.Size = new System.Drawing.Size(150, 150);
            this.chartAtt.TabIndex = 61;
            this.chartAtt.Child = null;
            // 
            // chartMeditation
            // 
            this.chartMeditation.Location = new System.Drawing.Point(206, 446);
            this.chartMeditation.Name = "chartMeditation";
            this.chartMeditation.Size = new System.Drawing.Size(150, 150);
            this.chartMeditation.TabIndex = 68;
            this.chartMeditation.Child = null;
            // 
            // labPressure
            // 
            this.labPressure.AutoSize = true;
            this.labPressure.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labPressure.Location = new System.Drawing.Point(390, 418);
            this.labPressure.Name = "labPressure";
            this.labPressure.Size = new System.Drawing.Size(72, 16);
            this.labPressure.TabIndex = 76;
            this.labPressure.Text = "壓力指數";
            // 
            // labAtt
            // 
            this.labAtt.AutoSize = true;
            this.labAtt.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labAtt.Location = new System.Drawing.Point(14, 418);
            this.labAtt.Name = "labAtt";
            this.labAtt.Size = new System.Drawing.Size(72, 16);
            this.labAtt.TabIndex = 77;
            this.labAtt.Text = "專注指數";
            // 
            // label_SleepQuality
            // 
            this.label_SleepQuality.AutoSize = true;
            this.label_SleepQuality.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_SleepQuality.Location = new System.Drawing.Point(766, 418);
            this.label_SleepQuality.Name = "label_SleepQuality";
            this.label_SleepQuality.Size = new System.Drawing.Size(104, 16);
            this.label_SleepQuality.TabIndex = 78;
            this.label_SleepQuality.Text = "睡眠品質指數";
            // 
            // label_Meditation
            // 
            this.label_Meditation.AutoSize = true;
            this.label_Meditation.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Meditation.Location = new System.Drawing.Point(202, 418);
            this.label_Meditation.Name = "label_Meditation";
            this.label_Meditation.Size = new System.Drawing.Size(72, 16);
            this.label_Meditation.TabIndex = 79;
            this.label_Meditation.Text = "放鬆指數";
            // 
            // label_Fatigue
            // 
            this.label_Fatigue.AutoSize = true;
            this.label_Fatigue.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Fatigue.Location = new System.Drawing.Point(578, 418);
            this.label_Fatigue.Name = "label_Fatigue";
            this.label_Fatigue.Size = new System.Drawing.Size(72, 16);
            this.label_Fatigue.TabIndex = 80;
            this.label_Fatigue.Text = "疲勞指數";
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxLogo.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxLogo.BackgroundImage = global::FirstChart.Properties.Resources.HK_SH;
            this.pictureBoxLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBoxLogo.Location = new System.Drawing.Point(939, 10);
            this.pictureBoxLogo.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(233, 101);
            this.pictureBoxLogo.TabIndex = 81;
            this.pictureBoxLogo.TabStop = false;
            // 
            // checkBox_Adult
            // 
            this.checkBox_Adult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox_Adult.AutoSize = true;
            this.checkBox_Adult.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Adult.Location = new System.Drawing.Point(966, 393);
            this.checkBox_Adult.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox_Adult.Name = "checkBox_Adult";
            this.checkBox_Adult.Size = new System.Drawing.Size(59, 20);
            this.checkBox_Adult.TabIndex = 82;
            this.checkBox_Adult.Text = "成人";
            this.checkBox_Adult.UseVisualStyleBackColor = true;
            this.checkBox_Adult.Click += new System.EventHandler(this.checkBox_Adult_Click);
            // 
            // checkBox_Children
            // 
            this.checkBox_Children.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox_Children.AutoSize = true;
            this.checkBox_Children.Font = new System.Drawing.Font("PMingLiU", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Children.Location = new System.Drawing.Point(1062, 393);
            this.checkBox_Children.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox_Children.Name = "checkBox_Children";
            this.checkBox_Children.Size = new System.Drawing.Size(59, 20);
            this.checkBox_Children.TabIndex = 83;
            this.checkBox_Children.Text = "小孩";
            this.checkBox_Children.UseVisualStyleBackColor = true;
            this.checkBox_Children.Click += new System.EventHandler(this.checkBox_Children_Click);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // viewerAtt
            // 
            this.viewerAtt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.viewerAtt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.viewerAtt.Location = new System.Drawing.Point(640, 333);
            this.viewerAtt.Name = "viewerAtt";
            this.viewerAtt.Size = new System.Drawing.Size(207, 47);
            this.viewerAtt.TabIndex = 87;
            this.viewerAtt.TabStop = false;
            this.viewerAtt.Visible = false;
            // 
            // FormIndexReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1181, 610);
            this.Controls.Add(this.viewerAtt);
            this.Controls.Add(this.checkBox_Children);
            this.Controls.Add(this.checkBox_Adult);
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.label_Fatigue);
            this.Controls.Add(this.label_Meditation);
            this.Controls.Add(this.label_SleepQuality);
            this.Controls.Add(this.labAtt);
            this.Controls.Add(this.labPressure);
            this.Controls.Add(this.chartSleepQuality);
            this.Controls.Add(this.chartFatigue);
            this.Controls.Add(this.chartPressure);
            this.Controls.Add(this.chartAtt);
            this.Controls.Add(this.chartMeditation);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chartLine);
            this.Controls.Add(this.textBoxTestItem);
            this.Controls.Add(this.labelTestItem);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textBoxAge);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.checkBox_Male);
            this.Controls.Add(this.checkBox_Female);
            this.Controls.Add(this.label_Date);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormIndexReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "指數報表";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormIndexReport_FormClosing);
            this.Load += new System.EventHandler(this.FormIndexReport_Load);
            this.Resize += new System.EventHandler(this.FormIndexReport_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewerAtt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxTestItem;
        private System.Windows.Forms.Label labelTestItem;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxAge;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.CheckBox checkBox_Male;
        private System.Windows.Forms.CheckBox checkBox_Female;
        private System.Windows.Forms.Label label_Date;
        private System.Windows.Forms.Integration.ElementHost chartLine;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Integration.ElementHost chartSleepQuality;
        private System.Windows.Forms.Integration.ElementHost chartFatigue;
        private System.Windows.Forms.Integration.ElementHost chartPressure;
        private System.Windows.Forms.Integration.ElementHost chartAtt;
        private System.Windows.Forms.Integration.ElementHost chartMeditation;
        private System.Windows.Forms.Label labPressure;
        private System.Windows.Forms.Label labAtt;
        private System.Windows.Forms.Label label_SleepQuality;
        private System.Windows.Forms.Label label_Meditation;
        private System.Windows.Forms.Label label_Fatigue;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.CheckBox checkBox_Adult;
        private System.Windows.Forms.CheckBox checkBox_Children;
        private System.Windows.Forms.PrintDialog printDialog1;
        private ChartDirector.WinChartViewer viewerAtt;
    }
}