namespace FirstChart
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBox_Male = new System.Windows.Forms.CheckBox();
            this.checkBox_Female = new System.Windows.Forms.CheckBox();
            this.label_Date = new System.Windows.Forms.Label();
            this.elementHost2 = new System.Windows.Forms.Integration.ElementHost();
            this.btn_print = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.piechartAttDistribution = new System.Windows.Forms.Integration.ElementHost();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.elementHost8 = new System.Windows.Forms.Integration.ElementHost();
            this.elementHost4 = new System.Windows.Forms.Integration.ElementHost();
            this.elementHost3 = new System.Windows.Forms.Integration.ElementHost();
            this.elementHost7 = new System.Windows.Forms.Integration.ElementHost();
            this.labPrs = new System.Windows.Forms.Label();
            this.labAtt = new System.Windows.Forms.Label();
            this.label_SleepQuality = new System.Windows.Forms.Label();
            this.label_Meditation = new System.Windows.Forms.Label();
            this.label_Fatigue = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.checkBox_Adult = new System.Windows.Forms.CheckBox();
            this.checkBox_Children = new System.Windows.Forms.CheckBox();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(777, 333);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(125, 25);
            this.textBox3.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.Location = new System.Drawing.Point(777, 315);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 14);
            this.label5.TabIndex = 22;
            this.label5.Text = "測試項目：";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(777, 280);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(125, 25);
            this.textBox2.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(777, 258);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 14);
            this.label4.TabIndex = 20;
            this.label4.Text = "姓名：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(827, 220);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(75, 25);
            this.textBox1.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(777, 224);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 14);
            this.label3.TabIndex = 18;
            this.label3.Text = "年齡";
            // 
            // checkBox_Male
            // 
            this.checkBox_Male.AutoSize = true;
            this.checkBox_Male.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Male.Location = new System.Drawing.Point(841, 191);
            this.checkBox_Male.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_Male.Name = "checkBox_Male";
            this.checkBox_Male.Size = new System.Drawing.Size(43, 18);
            this.checkBox_Male.TabIndex = 17;
            this.checkBox_Male.Text = "男";
            this.checkBox_Male.UseVisualStyleBackColor = true;
            this.checkBox_Male.Click += new System.EventHandler(this.checkBox_Male_Click);
            // 
            // checkBox_Female
            // 
            this.checkBox_Female.AutoSize = true;
            this.checkBox_Female.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.checkBox_Female.Location = new System.Drawing.Point(777, 191);
            this.checkBox_Female.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox_Female.Name = "checkBox_Female";
            this.checkBox_Female.Size = new System.Drawing.Size(43, 18);
            this.checkBox_Female.TabIndex = 16;
            this.checkBox_Female.Text = "女";
            this.checkBox_Female.UseVisualStyleBackColor = true;
            this.checkBox_Female.Click += new System.EventHandler(this.checkBox_Female_Click);
            // 
            // label_Date
            // 
            this.label_Date.AutoSize = true;
            this.label_Date.Font = new System.Drawing.Font("PMingLiU", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Date.Location = new System.Drawing.Point(777, 159);
            this.label_Date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Date.Name = "label_Date";
            this.label_Date.Size = new System.Drawing.Size(49, 14);
            this.label_Date.TabIndex = 15;
            this.label_Date.Text = "日期：";
            // 
            // elementHost2
            // 
            this.elementHost2.Location = new System.Drawing.Point(20, 13);
            this.elementHost2.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost2.Name = "elementHost2";
            this.elementHost2.Size = new System.Drawing.Size(736, 345);
            this.elementHost2.TabIndex = 40;
            this.elementHost2.Text = "elementHost1";
            this.elementHost2.Child = null;
            // 
            // btn_print
            // 
            this.btn_print.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_print.BackgroundImage")));
            this.btn_print.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_print.Location = new System.Drawing.Point(761, 632);
            this.btn_print.Margin = new System.Windows.Forms.Padding(4);
            this.btn_print.Name = "btn_print";
            this.btn_print.Size = new System.Drawing.Size(155, 55);
            this.btn_print.TabIndex = 41;
            this.btn_print.UseVisualStyleBackColor = true;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(761, 559);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 55);
            this.btnSave.TabIndex = 42;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnNext.BackgroundImage")));
            this.btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnNext.Location = new System.Drawing.Point(761, 486);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(155, 55);
            this.btnNext.TabIndex = 56;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // piechartAttDistribution
            // 
            this.piechartAttDistribution.Location = new System.Drawing.Point(470, 402);
            this.piechartAttDistribution.Margin = new System.Windows.Forms.Padding(4);
            this.piechartAttDistribution.Name = "piechartAttDistribution";
            this.piechartAttDistribution.Size = new System.Drawing.Size(286, 286);
            this.piechartAttDistribution.TabIndex = 74;
            this.piechartAttDistribution.Child = null;
            // 
            // elementHost1
            // 
            this.elementHost1.Location = new System.Drawing.Point(321, 402);
            this.elementHost1.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(125, 125);
            this.elementHost1.TabIndex = 71;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = null;
            // 
            // elementHost8
            // 
            this.elementHost8.Location = new System.Drawing.Point(172, 563);
            this.elementHost8.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost8.Name = "elementHost8";
            this.elementHost8.Size = new System.Drawing.Size(125, 125);
            this.elementHost8.TabIndex = 72;
            this.elementHost8.Text = "elementHost1";
            this.elementHost8.Child = null;
            // 
            // elementHost4
            // 
            this.elementHost4.Location = new System.Drawing.Point(20, 402);
            this.elementHost4.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost4.Name = "elementHost4";
            this.elementHost4.Size = new System.Drawing.Size(125, 125);
            this.elementHost4.TabIndex = 63;
            this.elementHost4.Text = "elementHost1";
            this.elementHost4.Child = null;
            // 
            // elementHost3
            // 
            this.elementHost3.Location = new System.Drawing.Point(172, 402);
            this.elementHost3.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost3.Name = "elementHost3";
            this.elementHost3.Size = new System.Drawing.Size(125, 125);
            this.elementHost3.TabIndex = 61;
            this.elementHost3.Text = "elementHost1";
            this.elementHost3.Child = null;
            // 
            // elementHost7
            // 
            this.elementHost7.Location = new System.Drawing.Point(20, 563);
            this.elementHost7.Margin = new System.Windows.Forms.Padding(4);
            this.elementHost7.Name = "elementHost7";
            this.elementHost7.Size = new System.Drawing.Size(125, 125);
            this.elementHost7.TabIndex = 68;
            this.elementHost7.Text = "elementHost1";
            this.elementHost7.Child = null;
            // 
            // labPrs
            // 
            this.labPrs.AutoSize = true;
            this.labPrs.Location = new System.Drawing.Point(17, 383);
            this.labPrs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labPrs.Name = "labPrs";
            this.labPrs.Size = new System.Drawing.Size(82, 15);
            this.labPrs.TabIndex = 76;
            this.labPrs.Text = "壓力指數：";
            // 
            // labAtt
            // 
            this.labAtt.AutoSize = true;
            this.labAtt.Location = new System.Drawing.Point(169, 383);
            this.labAtt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labAtt.Name = "labAtt";
            this.labAtt.Size = new System.Drawing.Size(82, 15);
            this.labAtt.TabIndex = 77;
            this.labAtt.Text = "專注指數：";
            // 
            // label_SleepQuality
            // 
            this.label_SleepQuality.AutoSize = true;
            this.label_SleepQuality.Location = new System.Drawing.Point(318, 383);
            this.label_SleepQuality.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_SleepQuality.Name = "label_SleepQuality";
            this.label_SleepQuality.Size = new System.Drawing.Size(112, 15);
            this.label_SleepQuality.TabIndex = 78;
            this.label_SleepQuality.Text = "睡眠品質指數：";
            // 
            // label_Meditation
            // 
            this.label_Meditation.AutoSize = true;
            this.label_Meditation.Location = new System.Drawing.Point(17, 544);
            this.label_Meditation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Meditation.Name = "label_Meditation";
            this.label_Meditation.Size = new System.Drawing.Size(82, 15);
            this.label_Meditation.TabIndex = 79;
            this.label_Meditation.Text = "放鬆指數：";
            // 
            // label_Fatigue
            // 
            this.label_Fatigue.AutoSize = true;
            this.label_Fatigue.Location = new System.Drawing.Point(169, 544);
            this.label_Fatigue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Fatigue.Name = "label_Fatigue";
            this.label_Fatigue.Size = new System.Drawing.Size(82, 15);
            this.label_Fatigue.TabIndex = 80;
            this.label_Fatigue.Text = "疲勞指數：";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(763, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(153, 52);
            this.pictureBox1.TabIndex = 81;
            this.pictureBox1.TabStop = false;
            // 
            // checkBox_Adult
            // 
            this.checkBox_Adult.AutoSize = true;
            this.checkBox_Adult.Location = new System.Drawing.Point(780, 402);
            this.checkBox_Adult.Name = "checkBox_Adult";
            this.checkBox_Adult.Size = new System.Drawing.Size(59, 19);
            this.checkBox_Adult.TabIndex = 82;
            this.checkBox_Adult.Text = "成人";
            this.checkBox_Adult.UseVisualStyleBackColor = true;
            this.checkBox_Adult.Click += new System.EventHandler(this.checkBox_Adult_Click);
            // 
            // checkBox_Children
            // 
            this.checkBox_Children.AutoSize = true;
            this.checkBox_Children.Location = new System.Drawing.Point(780, 441);
            this.checkBox_Children.Name = "checkBox_Children";
            this.checkBox_Children.Size = new System.Drawing.Size(59, 19);
            this.checkBox_Children.TabIndex = 83;
            this.checkBox_Children.Text = "小孩";
            this.checkBox_Children.UseVisualStyleBackColor = true;
            this.checkBox_Children.Click += new System.EventHandler(this.checkBox_Children_Click);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(921, 703);
            this.Controls.Add(this.checkBox_Children);
            this.Controls.Add(this.checkBox_Adult);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label_Fatigue);
            this.Controls.Add(this.label_Meditation);
            this.Controls.Add(this.label_SleepQuality);
            this.Controls.Add(this.labAtt);
            this.Controls.Add(this.labPrs);
            this.Controls.Add(this.piechartAttDistribution);
            this.Controls.Add(this.elementHost1);
            this.Controls.Add(this.elementHost8);
            this.Controls.Add(this.elementHost4);
            this.Controls.Add(this.elementHost3);
            this.Controls.Add(this.elementHost7);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btn_print);
            this.Controls.Add(this.elementHost2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.checkBox_Male);
            this.Controls.Add(this.checkBox_Female);
            this.Controls.Add(this.label_Date);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "指數報表";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBox_Male;
        private System.Windows.Forms.CheckBox checkBox_Female;
        private System.Windows.Forms.Label label_Date;
        private System.Windows.Forms.Integration.ElementHost elementHost2;
        private System.Windows.Forms.Button btn_print;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Integration.ElementHost piechartAttDistribution;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private System.Windows.Forms.Integration.ElementHost elementHost8;
        private System.Windows.Forms.Integration.ElementHost elementHost4;
        private System.Windows.Forms.Integration.ElementHost elementHost3;
        private System.Windows.Forms.Integration.ElementHost elementHost7;
        private System.Windows.Forms.Label labPrs;
        private System.Windows.Forms.Label labAtt;
        private System.Windows.Forms.Label label_SleepQuality;
        private System.Windows.Forms.Label label_Meditation;
        private System.Windows.Forms.Label label_Fatigue;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox checkBox_Adult;
        private System.Windows.Forms.CheckBox checkBox_Children;
        private System.Windows.Forms.PrintDialog printDialog1;
    }
}