namespace FirstChart
{
    partial class FormFlappyBird
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.trackBarPipeGap = new System.Windows.Forms.TrackBar();
            this.labelPipeGap = new System.Windows.Forms.Label();
            this.trackBarPipeSpacing = new System.Windows.Forms.TrackBar();
            this.labelPipeSpacing = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPipeGap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPipeSpacing)).BeginInit();
            this.SuspendLayout();
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // trackBarPipeGap
            // 
            this.trackBarPipeGap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarPipeGap.BackColor = System.Drawing.Color.SkyBlue;
            this.trackBarPipeGap.LargeChange = 20;
            this.trackBarPipeGap.Location = new System.Drawing.Point(727, 15);
            this.trackBarPipeGap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackBarPipeGap.Maximum = 300;
            this.trackBarPipeGap.Minimum = 150;
            this.trackBarPipeGap.Name = "trackBarPipeGap";
            this.trackBarPipeGap.Size = new System.Drawing.Size(260, 56);
            this.trackBarPipeGap.SmallChange = 10;
            this.trackBarPipeGap.TabIndex = 0;
            this.trackBarPipeGap.TickFrequency = 25;
            this.trackBarPipeGap.Value = 230;
            this.trackBarPipeGap.ValueChanged += new System.EventHandler(this.trackBarPipeGap_ValueChanged);
            // 
            // labelPipeGap
            // 
            this.labelPipeGap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPipeGap.BackColor = System.Drawing.Color.Transparent;
            this.labelPipeGap.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelPipeGap.ForeColor = System.Drawing.Color.White;
            this.labelPipeGap.Location = new System.Drawing.Point(539, 19);
            this.labelPipeGap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPipeGap.Name = "labelPipeGap";
            this.labelPipeGap.Size = new System.Drawing.Size(180, 29);
            this.labelPipeGap.TabIndex = 1;
            this.labelPipeGap.Text = "水管高度：230";
            this.labelPipeGap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // trackBarPipeSpacing
            // 
            this.trackBarPipeSpacing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarPipeSpacing.BackColor = System.Drawing.Color.SkyBlue;
            this.trackBarPipeSpacing.LargeChange = 25;
            this.trackBarPipeSpacing.Location = new System.Drawing.Point(727, 65);
            this.trackBarPipeSpacing.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trackBarPipeSpacing.Maximum = 500;
            this.trackBarPipeSpacing.Minimum = 180;
            this.trackBarPipeSpacing.Name = "trackBarPipeSpacing";
            this.trackBarPipeSpacing.Size = new System.Drawing.Size(260, 56);
            this.trackBarPipeSpacing.SmallChange = 10;
            this.trackBarPipeSpacing.TabIndex = 2;
            this.trackBarPipeSpacing.TickFrequency = 40;
            this.trackBarPipeSpacing.Value = 300;
            this.trackBarPipeSpacing.ValueChanged += new System.EventHandler(this.trackBarPipeSpacing_ValueChanged);
            // 
            // labelPipeSpacing
            // 
            this.labelPipeSpacing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPipeSpacing.BackColor = System.Drawing.Color.Transparent;
            this.labelPipeSpacing.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labelPipeSpacing.ForeColor = System.Drawing.Color.White;
            this.labelPipeSpacing.Location = new System.Drawing.Point(539, 69);
            this.labelPipeSpacing.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPipeSpacing.Name = "labelPipeSpacing";
            this.labelPipeSpacing.Size = new System.Drawing.Size(180, 29);
            this.labelPipeSpacing.TabIndex = 3;
            this.labelPipeSpacing.Text = "水管間距：300";
            this.labelPipeSpacing.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FormFlappyBird
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(1013, 650);
            this.Controls.Add(this.labelPipeSpacing);
            this.Controls.Add(this.trackBarPipeSpacing);
            this.Controls.Add(this.labelPipeGap);
            this.Controls.Add(this.trackBarPipeGap);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(847, 563);
            this.Name = "FormFlappyBird";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Flappy Bird 練習";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormFlappyBird_FormClosing);
            this.Load += new System.EventHandler(this.FormFlappyBird_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormFlappyBird_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FormFlappyBird_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPipeGap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPipeSpacing)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.TrackBar trackBarPipeGap;
        private System.Windows.Forms.Label labelPipeGap;
        private System.Windows.Forms.TrackBar trackBarPipeSpacing;
        private System.Windows.Forms.Label labelPipeSpacing;
    }
}
