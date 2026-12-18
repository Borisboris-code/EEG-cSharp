using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using WMPLib;

namespace FirstChart
{
    public partial class FormGame1 : Form
    {
        const int DefaultMeditationThreshold = 60;
        const int MaxMeditation = 100;
        const string ForestAudioFolder = "Audio\\Forest";

        readonly Timer forestTimer = new Timer();
        readonly string[] audioExtensions = { ".wav", ".mp3", ".wma", ".aac", ".m4a" };

        WindowsMediaPlayer forestPlayer;
        string[] forestAudioFiles = new string[0];
        int forestAudioIndex = 0;

        TrackBar trackBarThreshold;
        Label labelTitle;
        Label labelMeditation;
        Label labelThreshold;
        Label labelHint;

        int meditationThreshold = DefaultMeditationThreshold;
        int relaxedSeconds = 0;
        int relaxedFrameCount = 0;
        int animationFrame = 0;
        int fallbackSoundCooldown = 0;
        bool shouldPlayForestAudio = false;

        public FormGame1()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

            forestTimer.Interval = 30;
            forestTimer.Tick += forestTimer_Tick;
            BuildTrainingControls();
        }

        private void FormGame1_Load(object sender, EventArgs e)
        {
            Text = "\u6a21\u7d44\u4e09\uff1a\u8072\u666f\u68ee\u6797";
            BackColor = Color.FromArgb(214, 236, 224);
            BackgroundImage = null;
            HideOldPictureBoxes();
            LoadForestAudioFiles();
            forestTimer.Start();
        }

        private void FormGame1_FormClosing(object sender, FormClosingEventArgs e)
        {
            forestTimer.Stop();
            StopForestAudio();
        }

        private void FormGame1_Resize(object sender, EventArgs e)
        {
            Invalidate();
        }

        void HideOldPictureBoxes()
        {
            pBox1.Visible = false;
            pBox2.Visible = false;
            pBox3.Visible = false;
            pBox4.Visible = false;
            pBox5.Visible = false;
            pBox6.Visible = false;
            pBox7.Visible = false;
        }

        void BuildTrainingControls()
        {
            labelTitle = new Label();
            labelTitle.AutoSize = false;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("PMingLiU", 28F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelTitle.ForeColor = Color.FromArgb(34, 78, 66);
            labelTitle.Location = new Point(28, 24);
            labelTitle.Size = new Size(420, 54);
            labelTitle.Text = "\u8072\u666f\u68ee\u6797";

            labelHint = new Label();
            labelHint.AutoSize = false;
            labelHint.BackColor = Color.Transparent;
            labelHint.Font = new Font("PMingLiU", 15F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelHint.ForeColor = Color.FromArgb(53, 86, 76);
            labelHint.Location = new Point(31, 82);
            labelHint.Size = new Size(760, 34);
            labelHint.Text = "\u653e\u6162\u547c\u5438\uff0c\u63d0\u9ad8\u653e\u9b06\u5ea6\uff1b\u9054\u5230\u9580\u6abb\u6642\u68ee\u6797\u6703\u8b8a\u660e\u4eae\uff0c\u8072\u666f\u97f3\u6a94\u6703\u81ea\u52d5\u5faa\u74b0\u64ad\u653e\u3002";

            labelMeditation = new Label();
            labelMeditation.AutoSize = false;
            labelMeditation.BackColor = Color.Transparent;
            labelMeditation.Font = new Font("Arial", 18F, FontStyle.Bold);
            labelMeditation.ForeColor = Color.FromArgb(34, 78, 66);
            labelMeditation.Location = new Point(31, 126);
            labelMeditation.Size = new Size(280, 34);

            labelThreshold = new Label();
            labelThreshold.AutoSize = false;
            labelThreshold.BackColor = Color.Transparent;
            labelThreshold.Font = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
            labelThreshold.ForeColor = Color.FromArgb(34, 78, 66);
            labelThreshold.Location = new Point(31, 166);
            labelThreshold.Size = new Size(210, 32);

            trackBarThreshold = new TrackBar();
            trackBarThreshold.BackColor = Color.FromArgb(214, 236, 224);
            trackBarThreshold.Location = new Point(235, 160);
            trackBarThreshold.Minimum = 20;
            trackBarThreshold.Maximum = 90;
            trackBarThreshold.Value = meditationThreshold;
            trackBarThreshold.TickFrequency = 10;
            trackBarThreshold.SmallChange = 5;
            trackBarThreshold.LargeChange = 10;
            trackBarThreshold.Size = new Size(260, 45);
            trackBarThreshold.ValueChanged += trackBarThreshold_ValueChanged;

            Controls.Add(labelTitle);
            Controls.Add(labelHint);
            Controls.Add(labelMeditation);
            Controls.Add(labelThreshold);
            Controls.Add(trackBarThreshold);
            UpdateStatusText();
        }

        void LoadForestAudioFiles()
        {
            List<string> folders = new List<string>();
            folders.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ForestAudioFolder));
            folders.Add(Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\", ForestAudioFolder)));

            List<string> files = new List<string>();
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                    continue;

                string[] folderFiles = Directory.GetFiles(folder, "*.*", SearchOption.TopDirectoryOnly);
                foreach (string file in folderFiles)
                {
                    string extension = Path.GetExtension(file).ToLowerInvariant();
                    if (Array.IndexOf(audioExtensions, extension) >= 0)
                        files.Add(file);
                }
            }

            forestAudioFiles = files.ToArray();
            Array.Sort(forestAudioFiles, StringComparer.CurrentCultureIgnoreCase);
            forestAudioIndex = 0;

            if (forestAudioFiles.Length > 0)
            {
                forestPlayer = new WindowsMediaPlayer();
                forestPlayer.settings.autoStart = false;
                forestPlayer.PlayStateChange += forestPlayer_PlayStateChange;
            }
        }

        void forestPlayer_PlayStateChange(int newState)
        {
            if (!shouldPlayForestAudio || forestAudioFiles.Length == 0)
                return;

            WMPPlayState state = (WMPPlayState)newState;
            if (state == WMPPlayState.wmppsMediaEnded || state == WMPPlayState.wmppsStopped)
                BeginNextForestAudio();
        }

        void BeginForestAudio()
        {
            shouldPlayForestAudio = true;
            if (forestAudioFiles.Length == 0)
            {
                PlayFallbackSound();
                return;
            }

            if (forestPlayer == null)
                return;

            WMPPlayState state = forestPlayer.playState;
            if (state != WMPPlayState.wmppsPlaying && state != WMPPlayState.wmppsTransitioning && state != WMPPlayState.wmppsBuffering)
                BeginNextForestAudio();
        }

        void BeginNextForestAudio()
        {
            if (forestPlayer == null || forestAudioFiles.Length == 0)
                return;

            forestPlayer.URL = forestAudioFiles[forestAudioIndex];
            forestPlayer.controls.play();
            forestAudioIndex++;
            if (forestAudioIndex >= forestAudioFiles.Length)
                forestAudioIndex = 0;
        }

        void StopForestAudio()
        {
            shouldPlayForestAudio = false;
            if (forestPlayer != null)
                forestPlayer.controls.stop();
        }

        void PlayFallbackSound()
        {
            fallbackSoundCooldown--;
            if (fallbackSoundCooldown > 0)
                return;

            SystemSounds.Asterisk.Play();
            fallbackSoundCooldown = 150;
        }

        private void trackBarThreshold_ValueChanged(object sender, EventArgs e)
        {
            meditationThreshold = trackBarThreshold.Value;
            UpdateStatusText();
            Invalidate();
        }

        private void forestTimer_Tick(object sender, EventArgs e)
        {
            animationFrame++;
            float meditation = GetMeditation();
            bool isRelaxed = meditation >= meditationThreshold;

            if (isRelaxed)
            {
                relaxedFrameCount++;
                if (relaxedFrameCount >= 33)
                {
                    relaxedSeconds++;
                    relaxedFrameCount = 0;
                }

                BeginForestAudio();
            }
            else
            {
                relaxedFrameCount = 0;
                fallbackSoundCooldown = 0;
                StopForestAudio();
            }

            UpdateStatusText();
            Invalidate();
        }

        float GetMeditation()
        {
            float meditation = CLS_DATA.fMed;
            if (meditation < 0)
                meditation = 0;
            else if (meditation > MaxMeditation)
                meditation = MaxMeditation;
            return meditation;
        }

        void UpdateStatusText()
        {
            int meditation = Convert.ToInt32(GetMeditation());
            labelMeditation.Text = "\u76ee\u524d\u653e\u9b06\u5ea6\uff1a" + meditation;
            labelThreshold.Text = "\u8072\u666f\u9580\u6abb\uff1a" + meditationThreshold;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float meditation = GetMeditation();
            bool isRelaxed = meditation >= meditationThreshold;
            DrawForest(g, meditation, isRelaxed);
            DrawMeditationMeter(g, meditation);
            DrawBreathingGuide(g, isRelaxed);
            DrawSummary(g, isRelaxed);
        }

        void DrawForest(Graphics g, float meditation, bool isRelaxed)
        {
            int brightness = Convert.ToInt32(80 + meditation * 1.2f);
            if (!isRelaxed)
                brightness -= 28;

            Color skyTop = Color.FromArgb(Clamp(91 + brightness / 3), Clamp(159 + brightness / 4), Clamp(185 + brightness / 5));
            Color skyBottom = Color.FromArgb(Clamp(166 + brightness / 4), Clamp(218 + brightness / 5), Clamp(205 + brightness / 6));
            using (System.Drawing.Drawing2D.LinearGradientBrush skyBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, skyTop, skyBottom, 90f))
            {
                g.FillRectangle(skyBrush, ClientRectangle);
            }

            int groundY = ClientSize.Height - 150;
            using (SolidBrush farHillBrush = new SolidBrush(Color.FromArgb(128, 179, 137)))
            using (SolidBrush nearHillBrush = new SolidBrush(Color.FromArgb(82, 140, 92)))
            using (SolidBrush groundBrush = new SolidBrush(Color.FromArgb(52, 113, 75)))
            {
                g.FillEllipse(farHillBrush, -160, groundY - 120, ClientSize.Width + 320, 220);
                g.FillEllipse(nearHillBrush, -110, groundY - 58, ClientSize.Width + 220, 170);
                g.FillRectangle(groundBrush, 0, groundY, ClientSize.Width, ClientSize.Height - groundY);
            }

            DrawTrees(g, groundY);
            DrawStream(g, groundY, isRelaxed);
            DrawBirdNotes(g, isRelaxed);

            if (!isRelaxed)
            {
                using (SolidBrush dimBrush = new SolidBrush(Color.FromArgb(72, 35, 55, 64)))
                    g.FillRectangle(dimBrush, ClientRectangle);
            }
        }

        void DrawTrees(Graphics g, int groundY)
        {
            using (SolidBrush trunkBrush = new SolidBrush(Color.FromArgb(92, 67, 46)))
            using (SolidBrush treeDarkBrush = new SolidBrush(Color.FromArgb(37, 101, 72)))
            using (SolidBrush treeLightBrush = new SolidBrush(Color.FromArgb(63, 137, 81)))
            {
                for (int i = 0; i < 9; i++)
                {
                    int x = -70 + i * 135;
                    int trunkH = 110 + (i % 3) * 24;
                    int topY = groundY - trunkH - 115;
                    g.FillRectangle(trunkBrush, x + 58, groundY - trunkH, 24, trunkH);
                    DrawPine(g, i % 2 == 0 ? treeDarkBrush : treeLightBrush, x, topY, 140, 190);
                }
            }
        }

        void DrawPine(Graphics g, Brush brush, int x, int y, int width, int height)
        {
            Point[] top =
            {
                new Point(x + width / 2, y),
                new Point(x + 12, y + height / 2),
                new Point(x + width - 12, y + height / 2)
            };
            Point[] bottom =
            {
                new Point(x + width / 2, y + height / 3),
                new Point(x, y + height),
                new Point(x + width, y + height)
            };
            g.FillPolygon(brush, bottom);
            g.FillPolygon(brush, top);
        }

        void DrawStream(Graphics g, int groundY, bool isRelaxed)
        {
            Point[] stream =
            {
                new Point(ClientSize.Width / 2 - 70, groundY - 5),
                new Point(ClientSize.Width / 2 + 35, groundY + 16),
                new Point(ClientSize.Width / 2 + 120, ClientSize.Height),
                new Point(ClientSize.Width / 2 - 185, ClientSize.Height),
                new Point(ClientSize.Width / 2 - 120, groundY + 18)
            };

            using (SolidBrush waterBrush = new SolidBrush(isRelaxed ? Color.FromArgb(99, 183, 213) : Color.FromArgb(102, 128, 140)))
            using (Pen ripplePen = new Pen(Color.FromArgb(210, 246, 255), 3))
            {
                g.FillPolygon(waterBrush, stream);
                if (isRelaxed)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        int y = groundY + 26 + i * 22;
                        int offset = (animationFrame * 2 + i * 18) % 70;
                        g.DrawArc(ripplePen, ClientSize.Width / 2 - 145 + offset, y, 80, 18, 10, 140);
                    }
                }
            }
        }

        void DrawBirdNotes(Graphics g, bool isRelaxed)
        {
            if (!isRelaxed)
                return;

            using (Font font = new Font("Arial", 22F, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(37, 92, 113)))
            {
                int x = ClientSize.Width - 260 + (animationFrame % 80);
                int y = 106 + Convert.ToInt32(Math.Sin(animationFrame / 18.0) * 12);
                g.DrawString("\u266a", font, brush, x, y);
                g.DrawString("\u266a", font, brush, x + 54, y + 26);
                g.DrawString("\u266a", font, brush, x - 42, y + 42);
            }
        }

        void DrawMeditationMeter(Graphics g, float meditation)
        {
            int x = 34;
            int y = 214;
            int width = 410;
            int height = 34;
            int fillWidth = width * Convert.ToInt32(meditation) / MaxMeditation;
            int thresholdX = x + width * meditationThreshold / MaxMeditation;

            using (SolidBrush backBrush = new SolidBrush(Color.FromArgb(240, 250, 245)))
            using (SolidBrush fillBrush = new SolidBrush(meditation >= meditationThreshold ? Color.FromArgb(83, 171, 128) : Color.FromArgb(128, 153, 160)))
            using (Pen borderPen = new Pen(Color.FromArgb(34, 78, 66), 2))
            using (Pen thresholdPen = new Pen(Color.FromArgb(222, 120, 78), 3))
            using (Font font = new Font("PMingLiU", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(34, 78, 66)))
            {
                g.FillRectangle(backBrush, x, y, width, height);
                g.FillRectangle(fillBrush, x, y, fillWidth, height);
                g.DrawRectangle(borderPen, x, y, width, height);
                g.DrawLine(thresholdPen, thresholdX, y - 5, thresholdX, y + height + 5);
                g.DrawString("\u9580\u6abb", font, textBrush, thresholdX - 18, y + height + 9);
            }
        }

        void DrawBreathingGuide(Graphics g, bool isRelaxed)
        {
            int centerX = 170;
            int centerY = 340;
            int radius = isRelaxed
                ? 52 + Convert.ToInt32(Math.Sin(animationFrame / 22.0) * 12)
                : 42 + Convert.ToInt32(Math.Sin(animationFrame / 9.0) * 6);

            using (SolidBrush circleBrush = new SolidBrush(isRelaxed ? Color.FromArgb(112, 196, 168) : Color.FromArgb(162, 174, 176)))
            using (Pen circlePen = new Pen(Color.FromArgb(34, 78, 66), 3))
            using (Font font = new Font("PMingLiU", 15F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(34, 78, 66)))
            {
                g.FillEllipse(circleBrush, centerX - radius, centerY - radius, radius * 2, radius * 2);
                g.DrawEllipse(circlePen, centerX - radius, centerY - radius, radius * 2, radius * 2);
                g.DrawString(isRelaxed ? "\u4fdd\u6301" : "\u6162\u6162\u547c\u5438", font, textBrush, centerX - 48, centerY - 12);
            }
        }

        void DrawSummary(Graphics g, bool isRelaxed)
        {
            int panelX = ClientSize.Width - 330;
            int panelY = 34;
            int panelW = 290;
            int panelH = 176;
            string soundStatus = forestAudioFiles.Length > 0
                ? "\u8072\u666f\uff1a\u97f3\u6a94\u5faa\u74b0"
                : "\u8072\u666f\uff1a\u7b49\u5f85\u97f3\u6a94";

            using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(232, 250, 240)))
            using (Pen borderPen = new Pen(Color.FromArgb(66, 122, 94), 2))
            using (Font titleFont = new Font("PMingLiU", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (Font bodyFont = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136))))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(34, 78, 66)))
            {
                g.FillRectangle(panelBrush, panelX, panelY, panelW, panelH);
                g.DrawRectangle(borderPen, panelX, panelY, panelW, panelH);
                g.DrawString("\u68ee\u6797\u56de\u994b", titleFont, textBrush, panelX + 20, panelY + 18);
                g.DrawString("\u653e\u9b06\u7d2f\u7a4d\uff1a" + relaxedSeconds + " \u79d2", bodyFont, textBrush, panelX + 20, panelY + 62);
                g.DrawString(isRelaxed ? soundStatus : "\u8072\u666f\uff1a\u66ab\u505c", bodyFont, textBrush, panelX + 20, panelY + 98);
                g.DrawString(isRelaxed ? "\u72c0\u614b\uff1a\u60c5\u7dd2\u5e73\u7a69" : "\u72c0\u614b\uff1a\u8acb\u653e\u6162\u547c\u5438", bodyFont, textBrush, panelX + 20, panelY + 132);
            }
        }

        int Clamp(int value)
        {
            if (value < 0)
                return 0;
            if (value > 255)
                return 255;
            return value;
        }
    }
}
