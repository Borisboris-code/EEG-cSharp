using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FirstChart
{
    public class FormTumblerBalance : Form
    {
        const int MaxValue = 100;
        const int DefaultStabilityThreshold = 8;

        readonly Timer balanceTimer = new Timer();

        TrackBar trackBarThreshold;
        Label labelTitle;
        Label labelMeditation;
        Label labelStability;
        Label labelThreshold;
        Label labelHint;

        int stabilityThreshold = DefaultStabilityThreshold;
        float previousMeditation = -1f;
        float smoothedChange = 0f;
        float tumblerAngle = 0f;
        float targetAngle = 0f;
        int stableSeconds = 0;
        int stableFrameCount = 0;
        int animationFrame = 0;
        bool isFallen = false;

        public FormTumblerBalance()
        {
            Text = "\u6a21\u7d44\u56db\uff1a\u4e0d\u5012\u7fc1\u5e73\u8861";
            ClientSize = new Size(920, 620);
            MinimumSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(238, 243, 235);
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            balanceTimer.Interval = 30;
            balanceTimer.Tick += balanceTimer_Tick;

            BuildControls();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            balanceTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            balanceTimer.Stop();
            base.OnFormClosing(e);
        }

        void BuildControls()
        {
            labelTitle = new Label();
            labelTitle.AutoSize = false;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("PMingLiU", 28F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelTitle.ForeColor = Color.FromArgb(77, 64, 44);
            labelTitle.Location = new Point(28, 24);
            labelTitle.Size = new Size(460, 54);
            labelTitle.Text = "\u4e0d\u5012\u7fc1\u5e73\u8861";

            labelHint = new Label();
            labelHint.AutoSize = false;
            labelHint.BackColor = Color.Transparent;
            labelHint.Font = new Font("PMingLiU", 15F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelHint.ForeColor = Color.FromArgb(89, 75, 52);
            labelHint.Location = new Point(31, 82);
            labelHint.Size = new Size(740, 34);
            labelHint.Text = "\u7df4\u7fd2\u5e73\u7a69\u547c\u5438\uff1b\u653e\u9b06\u5ea6\u8d77\u4f0f\u8d8a\u5c0f\uff0c\u4e0d\u5012\u7fc1\u5c31\u8d8a\u7a69\u3002";

            labelMeditation = new Label();
            labelMeditation.AutoSize = false;
            labelMeditation.BackColor = Color.Transparent;
            labelMeditation.Font = new Font("Arial", 18F, FontStyle.Bold);
            labelMeditation.ForeColor = Color.FromArgb(77, 64, 44);
            labelMeditation.Location = new Point(31, 126);
            labelMeditation.Size = new Size(280, 34);

            labelStability = new Label();
            labelStability.AutoSize = false;
            labelStability.BackColor = Color.Transparent;
            labelStability.Font = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelStability.ForeColor = Color.FromArgb(77, 64, 44);
            labelStability.Location = new Point(31, 164);
            labelStability.Size = new Size(300, 32);

            labelThreshold = new Label();
            labelThreshold.AutoSize = false;
            labelThreshold.BackColor = Color.Transparent;
            labelThreshold.Font = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelThreshold.ForeColor = Color.FromArgb(77, 64, 44);
            labelThreshold.Location = new Point(31, 204);
            labelThreshold.Size = new Size(210, 32);

            trackBarThreshold = new TrackBar();
            trackBarThreshold.BackColor = BackColor;
            trackBarThreshold.Location = new Point(235, 198);
            trackBarThreshold.Minimum = 3;
            trackBarThreshold.Maximum = 20;
            trackBarThreshold.Value = stabilityThreshold;
            trackBarThreshold.TickFrequency = 2;
            trackBarThreshold.SmallChange = 1;
            trackBarThreshold.LargeChange = 2;
            trackBarThreshold.Size = new Size(260, 45);
            trackBarThreshold.ValueChanged += trackBarThreshold_ValueChanged;

            Controls.Add(labelTitle);
            Controls.Add(labelHint);
            Controls.Add(labelMeditation);
            Controls.Add(labelStability);
            Controls.Add(labelThreshold);
            Controls.Add(trackBarThreshold);
            UpdateStatusText();
        }

        private void trackBarThreshold_ValueChanged(object sender, EventArgs e)
        {
            stabilityThreshold = trackBarThreshold.Value;
            UpdateStatusText();
            Invalidate();
        }

        private void balanceTimer_Tick(object sender, EventArgs e)
        {
            animationFrame++;
            float meditation = GetMeditation();
            if (previousMeditation < 0)
                previousMeditation = meditation;

            float change = Math.Abs(meditation - previousMeditation);
            float direction = meditation >= previousMeditation ? 1f : -1f;
            previousMeditation = meditation;

            smoothedChange = smoothedChange * 0.82f + change * 0.18f;
            bool isStable = smoothedChange <= stabilityThreshold;

            if (isStable)
            {
                stableFrameCount++;
                if (stableFrameCount >= 33)
                {
                    stableSeconds++;
                    stableFrameCount = 0;
                }

                if (isFallen && smoothedChange < stabilityThreshold * 0.55f)
                    isFallen = false;
            }
            else
            {
                stableFrameCount = 0;
            }

            if (isFallen)
            {
                targetAngle = tumblerAngle >= 0 ? 74f : -74f;
            }
            else if (isStable)
            {
                targetAngle = Convert.ToSingle(Math.Sin(animationFrame / 18.0) * 3.5);
            }
            else
            {
                targetAngle = direction * Math.Min(68f, 12f + smoothedChange * 4.2f);
                if (Math.Abs(targetAngle) > 56f)
                    isFallen = true;
            }

            tumblerAngle += (targetAngle - tumblerAngle) * 0.16f;

            UpdateStatusText();
            Invalidate();
        }

        float GetMeditation()
        {
            float meditation = CLS_DATA.fMed;
            if (meditation < 0)
                meditation = 0;
            else if (meditation > MaxValue)
                meditation = MaxValue;
            return meditation;
        }

        void UpdateStatusText()
        {
            labelMeditation.Text = "\u76ee\u524d\u653e\u9b06\u5ea6\uff1a" + Convert.ToInt32(GetMeditation());
            labelStability.Text = "\u8d77\u4f0f\u8b8a\u5316\uff1a" + smoothedChange.ToString("0.0");
            labelThreshold.Text = "\u7a69\u5b9a\u9580\u6abb\uff1a" + stabilityThreshold;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isStable = smoothedChange <= stabilityThreshold && !isFallen;
            DrawBackground(g, isStable);
            DrawMeter(g);
            DrawTumbler(g, isStable);
            DrawSummary(g, isStable);
        }

        void DrawBackground(Graphics g, bool isStable)
        {
            using (LinearGradientBrush skyBrush = new LinearGradientBrush(
                ClientRectangle,
                isStable ? Color.FromArgb(224, 241, 232) : Color.FromArgb(222, 224, 219),
                isStable ? Color.FromArgb(246, 232, 194) : Color.FromArgb(214, 203, 190),
                90f))
            {
                g.FillRectangle(skyBrush, ClientRectangle);
            }

            int floorY = ClientSize.Height - 120;
            using (SolidBrush floorBrush = new SolidBrush(Color.FromArgb(190, 154, 107)))
            using (Pen linePen = new Pen(Color.FromArgb(132, 101, 70), 2))
            {
                g.FillRectangle(floorBrush, 0, floorY, ClientSize.Width, ClientSize.Height - floorY);
                for (int x = -40; x < ClientSize.Width + 60; x += 62)
                    g.DrawLine(linePen, x, floorY + 28, x + 42, ClientSize.Height);
            }
        }

        void DrawMeter(Graphics g)
        {
            int x = 34;
            int y = 254;
            int width = 410;
            int height = 34;
            int fillWidth = Convert.ToInt32(width * Math.Min(smoothedChange, 25f) / 25f);
            int thresholdX = x + Convert.ToInt32(width * stabilityThreshold / 25f);

            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(250, 246, 234)))
            using (SolidBrush fillBrush = new SolidBrush(smoothedChange <= stabilityThreshold ? Color.FromArgb(99, 174, 120) : Color.FromArgb(229, 116, 85)))
            using (Pen borderPen = new Pen(Color.FromArgb(90, 72, 49), 2))
            using (Pen thresholdPen = new Pen(Color.FromArgb(78, 110, 145), 3))
            using (Font font = new Font("PMingLiU", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(77, 64, 44)))
            {
                g.FillRectangle(backBrush, x, y, width, height);
                g.FillRectangle(fillBrush, x, y, fillWidth, height);
                g.DrawRectangle(borderPen, x, y, width, height);
                g.DrawLine(thresholdPen, thresholdX, y - 5, thresholdX, y + height + 5);
                g.DrawString("\u7a69\u5b9a\u7dda", font, textBrush, thresholdX - 26, y + height + 9);
            }
        }

        void DrawTumbler(Graphics g, bool isStable)
        {
            int centerX = ClientSize.Width / 2 + 120;
            int baseY = ClientSize.Height - 120;

            GraphicsState state = g.Save();
            g.TranslateTransform(centerX, baseY - 8);
            g.RotateTransform(tumblerAngle);
            g.TranslateTransform(-centerX, -(baseY - 8));

            Rectangle body = new Rectangle(centerX - 80, baseY - 230, 160, 210);
            Rectangle head = new Rectangle(centerX - 55, baseY - 300, 110, 110);
            using (SolidBrush bodyBrush = new SolidBrush(isStable ? Color.FromArgb(231, 89, 83) : Color.FromArgb(204, 93, 85)))
            using (SolidBrush faceBrush = new SolidBrush(Color.FromArgb(255, 218, 168)))
            using (SolidBrush cheekBrush = new SolidBrush(Color.FromArgb(244, 132, 124)))
            using (SolidBrush eyeBrush = new SolidBrush(Color.FromArgb(44, 38, 34)))
            using (Pen outlinePen = new Pen(Color.FromArgb(91, 58, 45), 4))
            {
                g.FillEllipse(bodyBrush, body);
                g.DrawEllipse(outlinePen, body);
                g.FillEllipse(faceBrush, head);
                g.DrawEllipse(outlinePen, head);
                g.FillEllipse(eyeBrush, centerX - 28, baseY - 262, 12, 12);
                g.FillEllipse(eyeBrush, centerX + 16, baseY - 262, 12, 12);
                g.FillEllipse(cheekBrush, centerX - 44, baseY - 238, 22, 14);
                g.FillEllipse(cheekBrush, centerX + 22, baseY - 238, 22, 14);
                if (isFallen)
                    g.DrawArc(outlinePen, centerX - 22, baseY - 229, 44, 28, 200, 140);
                else
                    g.DrawArc(outlinePen, centerX - 22, baseY - 245, 44, 30, 20, 140);
            }

            g.Restore(state);

            using (Pen shadowPen = new Pen(Color.FromArgb(90, 76, 62), 6))
                g.DrawArc(shadowPen, centerX - 110, baseY - 30, 220, 48, 0, 180);
        }

        void DrawSummary(Graphics g, bool isStable)
        {
            int panelX = ClientSize.Width - 330;
            int panelY = 34;
            int panelW = 290;
            int panelH = 176;

            using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(255, 249, 232)))
            using (Pen borderPen = new Pen(Color.FromArgb(137, 101, 70), 2))
            using (Font titleFont = new Font("PMingLiU", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (Font bodyFont = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(77, 64, 44)))
            {
                g.FillRectangle(panelBrush, panelX, panelY, panelW, panelH);
                g.DrawRectangle(borderPen, panelX, panelY, panelW, panelH);
                g.DrawString("\u5e73\u8861\u56de\u994b", titleFont, textBrush, panelX + 20, panelY + 18);
                g.DrawString("\u7a69\u5b9a\u7d2f\u7a4d\uff1a" + stableSeconds + " \u79d2", bodyFont, textBrush, panelX + 20, panelY + 62);
                g.DrawString(isFallen ? "\u72c0\u614b\uff1a\u5df2\u50be\u5012" : (isStable ? "\u72c0\u614b\uff1a\u4fdd\u6301\u76f4\u7acb" : "\u72c0\u614b\uff1a\u6416\u6643\u8b66\u793a"), bodyFont, textBrush, panelX + 20, panelY + 98);
                g.DrawString(isStable ? "\u56de\u994b\uff1a\u547c\u5438\u5e73\u7a69" : "\u56de\u994b\uff1a\u8acb\u653e\u6162\u8d77\u4f0f", bodyFont, textBrush, panelX + 20, panelY + 132);
            }
        }
    }
}
