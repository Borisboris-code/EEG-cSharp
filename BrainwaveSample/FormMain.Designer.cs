namespace FirstChart
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label_Message = new System.Windows.Forms.Label();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timerCheckConnection = new System.Windows.Forms.Timer(this.components);
            this.btnGame3 = new System.Windows.Forms.Button();
            this.btnChart = new System.Windows.Forms.Button();
            this.btn_Game2 = new System.Windows.Forms.Button();
            this.btn_Game1 = new System.Windows.Forms.Button();
            this.btnFlappyBird = new System.Windows.Forms.Button();
            this.pictureBox_Signal = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Signal)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "聯庚腦圖.JPG");
            // 
            // label_Message
            // 
            this.label_Message.AutoSize = true;
            this.label_Message.BackColor = System.Drawing.Color.Transparent;
            this.label_Message.Font = new System.Drawing.Font("DFKai-SB", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label_Message.ForeColor = System.Drawing.Color.Red;
            this.label_Message.Location = new System.Drawing.Point(480, 117);
            this.label_Message.Name = "label_Message";
            this.label_Message.Size = new System.Drawing.Size(0, 19);
            this.label_Message.TabIndex = 22;
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 1000;
            // 
            // timerCheckConnection
            // 
            this.timerCheckConnection.Interval = 10000;
            // 
            // btnGame3
            // 
            this.btnGame3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(126)))), ((int)(((byte)(72)))));
            this.btnGame3.BackgroundImage = null;
            this.btnGame3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(73)))), ((int)(((byte)(44)))));
            this.btnGame3.FlatAppearance.BorderSize = 3;
            this.btnGame3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGame3.Font = new System.Drawing.Font("PMingLiU", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnGame3.ForeColor = System.Drawing.Color.White;
            this.btnGame3.Location = new System.Drawing.Point(12, 232);
            this.btnGame3.Name = "btnGame3";
            this.btnGame3.Size = new System.Drawing.Size(160, 60);
            this.btnGame3.TabIndex = 94;
            this.btnGame3.Text = "記憶卡";
            this.btnGame3.UseVisualStyleBackColor = false;
            this.btnGame3.Click += new System.EventHandler(this.btnGame3_Click);
            // 
            // btnChart
            // 
            this.btnChart.BackColor = System.Drawing.Color.Maroon;
            this.btnChart.BackgroundImage = global::FirstChart.Properties.Resources.btnChart;
            this.btnChart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnChart.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnChart.FlatAppearance.BorderSize = 3;
            this.btnChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChart.Font = new System.Drawing.Font("PMingLiU", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnChart.Location = new System.Drawing.Point(12, 145);
            this.btnChart.Name = "btnChart";
            this.btnChart.Size = new System.Drawing.Size(160, 60);
            this.btnChart.TabIndex = 93;
            this.btnChart.UseVisualStyleBackColor = false;
            this.btnChart.Click += new System.EventHandler(this.btnChart_Click);
            // 
            // btn_Game2
            // 
            this.btn_Game2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(184)))), ((int)(((byte)(120)))));
            this.btn_Game2.BackgroundImage = null;
            this.btn_Game2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(92)))), ((int)(((byte)(62)))));
            this.btn_Game2.FlatAppearance.BorderSize = 3;
            this.btn_Game2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Game2.Font = new System.Drawing.Font("PMingLiU", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Game2.ForeColor = System.Drawing.Color.White;
            this.btn_Game2.Location = new System.Drawing.Point(12, 70);
            this.btn_Game2.Name = "btn_Game2";
            this.btn_Game2.Size = new System.Drawing.Size(160, 60);
            this.btn_Game2.TabIndex = 92;
            this.btn_Game2.Text = "心靈澆花";
            this.btn_Game2.UseVisualStyleBackColor = false;
            this.btn_Game2.Click += new System.EventHandler(this.btn_Game2_Click);
            // 
            // btn_Game1
            // 
            this.btn_Game1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(122)))), ((int)(((byte)(94)))));
            this.btn_Game1.BackgroundImage = null;
            this.btn_Game1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(78)))), ((int)(((byte)(66)))));
            this.btn_Game1.FlatAppearance.BorderSize = 3;
            this.btn_Game1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Game1.Font = new System.Drawing.Font("PMingLiU", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Game1.ForeColor = System.Drawing.Color.White;
            this.btn_Game1.Location = new System.Drawing.Point(12, 12);
            this.btn_Game1.Name = "btn_Game1";
            this.btn_Game1.Size = new System.Drawing.Size(160, 49);
            this.btn_Game1.TabIndex = 91;
            this.btn_Game1.Text = "聲景森林";
            this.btn_Game1.UseVisualStyleBackColor = false;
            this.btn_Game1.Click += new System.EventHandler(this.btn_Game1_Click);
            // 
            // btnFlappyBird
            // 
            this.btnFlappyBird.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(222)))), ((int)(((byte)(74)))));
            this.btnFlappyBird.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(98)))), ((int)(((byte)(49)))));
            this.btnFlappyBird.FlatAppearance.BorderSize = 3;
            this.btnFlappyBird.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFlappyBird.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFlappyBird.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(84)))), ((int)(((byte)(99)))));
            this.btnFlappyBird.Location = new System.Drawing.Point(12, 309);
            this.btnFlappyBird.Name = "btnFlappyBird";
            this.btnFlappyBird.Size = new System.Drawing.Size(160, 60);
            this.btnFlappyBird.TabIndex = 95;
            this.btnFlappyBird.Text = "Flappy";
            this.btnFlappyBird.UseVisualStyleBackColor = false;
            this.btnFlappyBird.Click += new System.EventHandler(this.btnFlappyBird_Click);
            // 
            // pictureBox_Signal
            // 
            this.pictureBox_Signal.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox_Signal.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox_Signal.BackgroundImage")));
            this.pictureBox_Signal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox_Signal.Location = new System.Drawing.Point(278, 11);
            this.pictureBox_Signal.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox_Signal.Name = "pictureBox_Signal";
            this.pictureBox_Signal.Size = new System.Drawing.Size(121, 119);
            this.pictureBox_Signal.TabIndex = 67;
            this.pictureBox_Signal.TabStop = false;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(475, 391);
            this.Controls.Add(this.btnFlappyBird);
            this.Controls.Add(this.btnGame3);
            this.Controls.Add(this.btnChart);
            this.Controls.Add(this.btn_Game2);
            this.Controls.Add(this.btn_Game1);
            this.Controls.Add(this.pictureBox_Signal);
            this.Controls.Add(this.label_Message);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormMain";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_Signal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label_Message;
        private System.Windows.Forms.PictureBox pictureBox_Signal;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timerCheckConnection;
        private System.Windows.Forms.Button btn_Game2;
        private System.Windows.Forms.Button btn_Game1;
        private System.Windows.Forms.Button btnChart;
        private System.Windows.Forms.Button btnGame3;
        private System.Windows.Forms.Button btnFlappyBird;
    }
}

