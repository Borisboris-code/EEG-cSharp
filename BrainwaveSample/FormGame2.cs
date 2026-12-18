using System;
using System.Drawing;
using System.Windows.Forms;

namespace FirstChart
{
    public partial class FormGame2 : Form
    {
        const int DefaultAttentionThreshold = 60;
        const int MaxAttention = 100;

        TrackBar trackBarThreshold;
        Label labelTitle;
        Label labelAttention;
        Label labelThreshold;
        Label labelHint;

        int attentionThreshold = DefaultAttentionThreshold;
        float flowerGrowth = 0f;
        int wateringFrame = 0;
        int focusedSeconds = 0;
        int focusFrameCount = 0;

        public FormGame2()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            BuildTrainingControls();
        }

        private void FormGame2_Load(object sender, EventArgs e)
        {
            Text = "模組一：心靈澆花";
            BackColor = Color.FromArgb(231, 248, 232);
            BackgroundImage = null;
            pBox1.Visible = false;
            timer1.Enabled = true;
        }

        private void FormGame2_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Enabled = false;
        }

        private void FormGame2_Resize(object sender, EventArgs e)
        {
            Invalidate();
        }

        void BuildTrainingControls()
        {
            labelTitle = new Label();
            labelTitle.AutoSize = false;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("PMingLiU", 28F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelTitle.ForeColor = Color.FromArgb(39, 92, 62);
            labelTitle.Location = new Point(28, 24);
            labelTitle.Size = new Size(420, 54);
            labelTitle.Text = "心靈澆花";

            labelHint = new Label();
            labelHint.AutoSize = false;
            labelHint.BackColor = Color.Transparent;
            labelHint.Font = new Font("PMingLiU", 15F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelHint.ForeColor = Color.FromArgb(59, 91, 68);
            labelHint.Location = new Point(31, 82);
            labelHint.Size = new Size(620, 34);
            labelHint.Text = "專注度達到門檻時，水壺會澆水，花朵會慢慢長大。";

            labelAttention = new Label();
            labelAttention.AutoSize = false;
            labelAttention.BackColor = Color.Transparent;
            labelAttention.Font = new Font("Arial", 18F, FontStyle.Bold);
            labelAttention.ForeColor = Color.FromArgb(39, 92, 62);
            labelAttention.Location = new Point(31, 126);
            labelAttention.Size = new Size(280, 34);

            labelThreshold = new Label();
            labelThreshold.AutoSize = false;
            labelThreshold.BackColor = Color.Transparent;
            labelThreshold.Font = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelThreshold.ForeColor = Color.FromArgb(39, 92, 62);
            labelThreshold.Location = new Point(31, 166);
            labelThreshold.Size = new Size(210, 32);

            trackBarThreshold = new TrackBar();
            trackBarThreshold.BackColor = Color.FromArgb(231, 248, 232);
            trackBarThreshold.Location = new Point(235, 160);
            trackBarThreshold.Minimum = 20;
            trackBarThreshold.Maximum = 90;
            trackBarThreshold.Value = attentionThreshold;
            trackBarThreshold.TickFrequency = 10;
            trackBarThreshold.SmallChange = 5;
            trackBarThreshold.LargeChange = 10;
            trackBarThreshold.Size = new Size(260, 45);
            trackBarThreshold.ValueChanged += trackBarThreshold_ValueChanged;

            Controls.Add(labelTitle);
            Controls.Add(labelHint);
            Controls.Add(labelAttention);
            Controls.Add(labelThreshold);
            Controls.Add(trackBarThreshold);
            UpdateStatusText();
        }

        private void trackBarThreshold_ValueChanged(object sender, EventArgs e)
        {
            attentionThreshold = trackBarThreshold.Value;
            UpdateStatusText();
            Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            float attention = CLS_DATA.fAtt;
            if (attention < 0)
                attention = 0;
            else if (attention > MaxAttention)
                attention = MaxAttention;

            bool isFocused = attention >= attentionThreshold;
            if (isFocused)
            {
                flowerGrowth += 0.0045f + attention / 35000f;
                if (flowerGrowth > 1f)
                    flowerGrowth = 1f;

                wateringFrame = (wateringFrame + 1) % 24;
                focusFrameCount++;
                if (focusFrameCount >= 33)
                {
                    focusedSeconds++;
                    focusFrameCount = 0;
                }
            }
            else
            {
                wateringFrame = 0;
                focusFrameCount = 0;
            }

            UpdateStatusText();
            Invalidate();
        }

        void UpdateStatusText()
        {
            int attention = Convert.ToInt32(CLS_DATA.fAtt);
            if (attention < 0)
                attention = 0;
            else if (attention > MaxAttention)
                attention = MaxAttention;

            labelAttention.Text = "目前專注度：" + attention;
            labelThreshold.Text = "澆水門檻：" + attentionThreshold;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawGarden(g);
            DrawAttentionMeter(g);
            DrawWateringCan(g);
            DrawFlower(g);
            DrawTrainingSummary(g);
        }

        void DrawGarden(Graphics g)
        {
            Rectangle sky = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            using (SolidBrush skyBrush = new SolidBrush(Color.FromArgb(218, 246, 236)))
                g.FillRectangle(skyBrush, sky);

            int groundY = ClientSize.Height - 145;
            using (SolidBrush hillBrush = new SolidBrush(Color.FromArgb(178, 226, 160)))
            using (SolidBrush groundBrush = new SolidBrush(Color.FromArgb(114, 181, 100)))
            using (SolidBrush soilBrush = new SolidBrush(Color.FromArgb(139, 94, 58)))
            {
                g.FillEllipse(hillBrush, -120, groundY - 70, ClientSize.Width + 240, 180);
                g.FillRectangle(groundBrush, 0, groundY, ClientSize.Width, ClientSize.Height - groundY);
                g.FillEllipse(soilBrush, ClientSize.Width / 2 - 145, groundY + 36, 290, 62);
            }
        }

        void DrawAttentionMeter(Graphics g)
        {
            int x = 34;
            int y = 214;
            int width = 410;
            int height = 34;
            int attention = Convert.ToInt32(CLS_DATA.fAtt);
            if (attention < 0)
                attention = 0;
            else if (attention > MaxAttention)
                attention = MaxAttention;

            int fillWidth = width * attention / MaxAttention;
            int thresholdX = x + width * attentionThreshold / MaxAttention;

            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(245, 252, 244)))
            using (SolidBrush fillBrush = new SolidBrush(attention >= attentionThreshold ? Color.FromArgb(76, 175, 98) : Color.FromArgb(239, 177, 83)))
            using (Pen borderPen = new Pen(Color.FromArgb(65, 112, 75), 2))
            using (Pen thresholdPen = new Pen(Color.FromArgb(190, 63, 52), 3))
            using (Font font = new Font("Arial", 11F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(65, 112, 75)))
            {
                g.FillRectangle(backBrush, x, y, width, height);
                g.FillRectangle(fillBrush, x, y, fillWidth, height);
                g.DrawRectangle(borderPen, x, y, width, height);
                g.DrawLine(thresholdPen, thresholdX, y - 5, thresholdX, y + height + 5);
                g.DrawString("門檻", font, textBrush, thresholdX - 18, y + height + 9);
            }
        }

        void DrawWateringCan(Graphics g)
        {
            int groundY = ClientSize.Height - 145;
            bool isFocused = CLS_DATA.fAtt >= attentionThreshold;
            int canX = ClientSize.Width / 2 - 300;
            int canY = groundY - 90;

            using (SolidBrush canBrush = new SolidBrush(Color.FromArgb(85, 154, 190)))
            using (SolidBrush canLightBrush = new SolidBrush(Color.FromArgb(136, 195, 218)))
            using (Pen canPen = new Pen(Color.FromArgb(44, 97, 126), 4))
            using (Pen waterPen = new Pen(Color.FromArgb(64, 151, 209), 3))
            {
                Rectangle body = new Rectangle(canX, canY, 112, 68);
                g.FillEllipse(canLightBrush, canX + 62, canY + 10, 70, 48);
                g.DrawEllipse(canPen, canX + 62, canY + 10, 70, 48);
                g.FillRectangle(canBrush, body);
                g.DrawRectangle(canPen, body);
                g.DrawLine(canPen, canX + 112, canY + 22, canX + 190, canY - 18);
                g.DrawLine(canPen, canX + 112, canY + 40, canX + 190, canY - 4);

                if (isFocused)
                {
                    for (int i = 0; i < 9; i++)
                    {
                        int startX = canX + 185 + i * 10;
                        int startY = canY - 4 + (i % 3) * 3;
                        int endY = groundY + 38 - ((wateringFrame + i * 3) % 18);
                        g.DrawLine(waterPen, startX, startY, startX + 24, endY);
                    }
                }
            }
        }

        void DrawFlower(Graphics g)
        {
            int groundY = ClientSize.Height - 145;
            int centerX = ClientSize.Width / 2 + 110;
            int baseY = groundY + 52;
            int stemHeight = Convert.ToInt32(48 + 170 * flowerGrowth);
            int flowerY = baseY - stemHeight;
            int bloomSize = Convert.ToInt32(22 + 62 * flowerGrowth);

            using (Pen stemPen = new Pen(Color.FromArgb(50, 132, 64), 8))
            using (SolidBrush leafBrush = new SolidBrush(Color.FromArgb(73, 163, 84)))
            using (SolidBrush petalBrush = new SolidBrush(Color.FromArgb(239, 101, 117)))
            using (SolidBrush petalLightBrush = new SolidBrush(Color.FromArgb(255, 151, 157)))
            using (SolidBrush centerBrush = new SolidBrush(Color.FromArgb(255, 214, 88)))
            using (Pen outlinePen = new Pen(Color.FromArgb(105, 92, 54), 2))
            {
                g.DrawLine(stemPen, centerX, baseY, centerX, flowerY);
                g.FillEllipse(leafBrush, centerX - 66, baseY - stemHeight / 2, 58, 28);
                g.FillEllipse(leafBrush, centerX + 10, baseY - stemHeight / 2 - 24, 58, 28);

                if (flowerGrowth > 0.18f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = Math.PI * 2 * i / 8;
                        int px = centerX + Convert.ToInt32(Math.Cos(angle) * bloomSize * 0.45) - bloomSize / 2;
                        int py = flowerY + Convert.ToInt32(Math.Sin(angle) * bloomSize * 0.45) - bloomSize / 2;
                        g.FillEllipse(i % 2 == 0 ? petalBrush : petalLightBrush, px, py, bloomSize, bloomSize);
                        g.DrawEllipse(outlinePen, px, py, bloomSize, bloomSize);
                    }
                }

                int centerSize = Convert.ToInt32(18 + 26 * flowerGrowth);
                g.FillEllipse(centerBrush, centerX - centerSize / 2, flowerY - centerSize / 2, centerSize, centerSize);
                g.DrawEllipse(outlinePen, centerX - centerSize / 2, flowerY - centerSize / 2, centerSize, centerSize);
            }
        }

        void DrawTrainingSummary(Graphics g)
        {
            int panelX = ClientSize.Width - 330;
            int panelY = 34;
            int panelW = 290;
            int panelH = 158;
            int growthPercent = Convert.ToInt32(flowerGrowth * 100);

            using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(235, 255, 245)))
            using (Pen borderPen = new Pen(Color.FromArgb(88, 145, 101), 2))
            using (Font titleFont = new Font("PMingLiU", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)))
            )
            using (Font bodyFont = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(39, 92, 62)))
            {
                g.FillRectangle(panelBrush, panelX, panelY, panelW, panelH);
                g.DrawRectangle(borderPen, panelX, panelY, panelW, panelH);
                g.DrawString("訓練回饋", titleFont, textBrush, panelX + 20, panelY + 18);
                g.DrawString("花朵成長：" + growthPercent + "%", bodyFont, textBrush, panelX + 20, panelY + 62);
                g.DrawString("累積專注：" + focusedSeconds + " 秒", bodyFont, textBrush, panelX + 20, panelY + 98);
                g.DrawString(CLS_DATA.fAtt >= attentionThreshold ? "狀態：正在澆水" : "狀態：請放慢呼吸並專注", bodyFont, textBrush, panelX + 20, panelY + 132);
            }
        }
    }
}
