using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FirstChart
{
    public partial class FormFlappyBird : Form
    {
        class Pipe
        {
            public int X;
            public int GapCenterY;
            public bool Scored;
        }

        const int BirdX = 150;
        const int BirdSize = 34;
        const int PipeWidth = 78;
        const int GroundHeight = 58;

        readonly Random random = new Random();
        readonly List<Pipe> pipes = new List<Pipe>();

        float birdY;
        float birdTargetY;
        int score;
        int bestScore;
        int frameCount;
        int pipeGap = 230;
        int pipeSpacing = 300;
        bool gameRunning;
        bool gameOver;

        public FormFlappyBird()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        private void FormFlappyBird_Load(object sender, EventArgs e)
        {
            trackBarPipeGap.Value = pipeGap;
            trackBarPipeSpacing.Value = pipeSpacing;
            UpdatePipeGapText();
            UpdatePipeSpacingText();
            ResetGame();
            gameTimer.Start();
        }

        private void FormFlappyBird_FormClosing(object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();
        }

        private void FormFlappyBird_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                RestartIfGameOver();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && gameOver)
            {
                ResetGame();
            }
        }

        private void FormFlappyBird_MouseDown(object sender, MouseEventArgs e)
        {
            RestartIfGameOver();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameRunning)
            {
                Invalidate();
                return;
            }

            frameCount++;
            UpdateBirdByAttention();

            if (pipes.Count == 0 || ClientSize.Width - pipes[pipes.Count - 1].X > pipeSpacing)
                AddPipe();

            for (int i = 0; i < pipes.Count; i++)
            {
                pipes[i].X -= 5;

                if (!pipes[i].Scored && pipes[i].X + PipeWidth < BirdX)
                {
                    pipes[i].Scored = true;
                    score++;
                    if (score > bestScore)
                        bestScore = score;
                }
            }

            if (pipes.Count > 0 && pipes[0].X + PipeWidth < 0)
                pipes.RemoveAt(0);

            if (IsHit())
            {
                gameRunning = false;
                gameOver = true;
            }

            Invalidate();
        }

        void ResetGame()
        {
            pipes.Clear();
            score = 0;
            frameCount = 0;
            birdY = ClientSize.Height / 2;
            birdTargetY = birdY;
            gameRunning = true;
            gameOver = false;

            AddPipe(ClientSize.Width + 120);
            AddPipe(ClientSize.Width + 120 + pipeSpacing);
            Invalidate();
        }

        void RestartIfGameOver()
        {
            if (gameOver)
                ResetGame();
        }

        void UpdateBirdByAttention()
        {
            float attention = CLS_DATA.fAtt;
            if (attention < 0)
                attention = 0;
            else if (attention > 100)
                attention = 100;

            int topY = 25;
            int bottomY = ClientSize.Height - GroundHeight - BirdSize - 15;
            float ratio = attention / 100f;
            birdTargetY = bottomY - (bottomY - topY) * ratio;
            birdY += (birdTargetY - birdY) * 0.14f;
        }

        void AddPipe()
        {
            AddPipe(ClientSize.Width + 40);
        }

        void AddPipe(int x)
        {
            int halfGap = pipeGap / 2;
            int topLimit = 80 + halfGap;
            int bottomLimit = ClientSize.Height - GroundHeight - 60 - (pipeGap - halfGap);
            if (bottomLimit <= topLimit)
                bottomLimit = topLimit + 1;

            pipes.Add(new Pipe
            {
                X = x,
                GapCenterY = random.Next(topLimit, bottomLimit),
                Scored = false
            });
        }

        bool IsHit()
        {
            Rectangle bird = GetBirdRectangle();
            if (bird.Top < 0 || bird.Bottom > ClientSize.Height - GroundHeight)
                return true;

            for (int i = 0; i < pipes.Count; i++)
            {
                int gapTop = GetGapTop(pipes[i]);
                int gapBottom = GetGapBottom(pipes[i]);
                Rectangle topPipe = new Rectangle(pipes[i].X, 0, PipeWidth, gapTop);
                Rectangle bottomPipe = new Rectangle(
                    pipes[i].X,
                    gapBottom,
                    PipeWidth,
                    ClientSize.Height - GroundHeight - gapBottom);

                if (bird.IntersectsWith(topPipe) || bird.IntersectsWith(bottomPipe))
                    return true;
            }

            return false;
        }

        Rectangle GetBirdRectangle()
        {
            return new Rectangle(BirdX, Convert.ToInt32(birdY), BirdSize, BirdSize);
        }

        int GetGapTop(Pipe pipe)
        {
            return pipe.GapCenterY - pipeGap / 2;
        }

        int GetGapBottom(Pipe pipe)
        {
            return GetGapTop(pipe) + pipeGap;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawSky(g);
            DrawPipes(g);
            DrawGround(g);
            DrawBird(g);
            DrawScore(g);

            if (gameOver)
                DrawGameOver(g);
        }

        void DrawSky(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(116, 202, 232)))
                g.FillRectangle(brush, ClientRectangle);

            using (SolidBrush cloudBrush = new SolidBrush(Color.FromArgb(235, 250, 255)))
            {
                int cloudOffset = frameCount % 260;
                DrawCloud(g, cloudBrush, 80 - cloudOffset, 95);
                DrawCloud(g, cloudBrush, 360 - cloudOffset, 145);
                DrawCloud(g, cloudBrush, 620 - cloudOffset, 80);
                DrawCloud(g, cloudBrush, 880 - cloudOffset, 130);
            }
        }

        void DrawCloud(Graphics g, Brush brush, int x, int y)
        {
            g.FillEllipse(brush, x, y + 15, 70, 30);
            g.FillEllipse(brush, x + 18, y, 44, 44);
            g.FillEllipse(brush, x + 45, y + 8, 48, 38);
        }

        void DrawPipes(Graphics g)
        {
            using (SolidBrush pipeBrush = new SolidBrush(Color.FromArgb(42, 168, 85)))
            using (SolidBrush pipeLightBrush = new SolidBrush(Color.FromArgb(82, 211, 111)))
            using (Pen edgePen = new Pen(Color.FromArgb(17, 101, 52), 3))
            {
                for (int i = 0; i < pipes.Count; i++)
                {
                    Pipe pipe = pipes[i];
                    int gapTop = GetGapTop(pipe);
                    int gapBottom = GetGapBottom(pipe);
                    Rectangle topPipe = new Rectangle(pipe.X, 0, PipeWidth, gapTop);
                    Rectangle topCap = new Rectangle(pipe.X - 8, gapTop - 24, PipeWidth + 16, 24);
                    Rectangle bottomPipe = new Rectangle(
                        pipe.X,
                        gapBottom,
                        PipeWidth,
                        ClientSize.Height - GroundHeight - gapBottom);
                    Rectangle bottomCap = new Rectangle(pipe.X - 8, gapBottom, PipeWidth + 16, 24);

                    g.FillRectangle(pipeBrush, topPipe);
                    g.FillRectangle(pipeBrush, topCap);
                    g.FillRectangle(pipeBrush, bottomPipe);
                    g.FillRectangle(pipeBrush, bottomCap);

                    g.FillRectangle(pipeLightBrush, pipe.X + 12, 0, 12, gapTop);
                    g.FillRectangle(pipeLightBrush, pipe.X + 12, gapBottom, 12, bottomPipe.Height);

                    g.DrawRectangle(edgePen, topPipe);
                    g.DrawRectangle(edgePen, topCap);
                    g.DrawRectangle(edgePen, bottomPipe);
                    g.DrawRectangle(edgePen, bottomCap);
                }
            }
        }

        void DrawGround(Graphics g)
        {
            int groundY = ClientSize.Height - GroundHeight;
            using (SolidBrush grassBrush = new SolidBrush(Color.FromArgb(84, 181, 67)))
            using (SolidBrush dirtBrush = new SolidBrush(Color.FromArgb(207, 151, 83)))
            using (Pen linePen = new Pen(Color.FromArgb(125, 92, 53), 2))
            {
                g.FillRectangle(grassBrush, 0, groundY, ClientSize.Width, 12);
                g.FillRectangle(dirtBrush, 0, groundY + 12, ClientSize.Width, GroundHeight - 12);

                for (int x = -30; x < ClientSize.Width + 40; x += 34)
                    g.DrawLine(linePen, x, groundY + 12, x + 24, groundY + GroundHeight);
            }
        }

        void DrawBird(Graphics g)
        {
            Rectangle bird = GetBirdRectangle();
            using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(255, 222, 74)))
            using (SolidBrush wingBrush = new SolidBrush(Color.FromArgb(255, 170, 57)))
            using (SolidBrush eyeBrush = new SolidBrush(Color.White))
            using (SolidBrush pupilBrush = new SolidBrush(Color.Black))
            using (SolidBrush beakBrush = new SolidBrush(Color.FromArgb(245, 98, 49)))
            using (Pen outlinePen = new Pen(Color.FromArgb(128, 84, 24), 2))
            {
                g.FillEllipse(bodyBrush, bird);
                g.DrawEllipse(outlinePen, bird);

                Point[] beak =
                {
                    new Point(bird.Right - 3, bird.Top + 14),
                    new Point(bird.Right + 18, bird.Top + 21),
                    new Point(bird.Right - 3, bird.Top + 27)
                };
                g.FillPolygon(beakBrush, beak);
                g.DrawPolygon(outlinePen, beak);

                g.FillEllipse(wingBrush, bird.Left + 6, bird.Top + 18, 16, 12);
                g.DrawArc(outlinePen, bird.Left + 5, bird.Top + 17, 18, 14, 20, 160);

                g.FillEllipse(eyeBrush, bird.Left + 19, bird.Top + 7, 10, 10);
                g.FillEllipse(pupilBrush, bird.Left + 23, bird.Top + 10, 4, 4);
            }
        }

        void DrawScore(Graphics g)
        {
            using (Font scoreFont = new Font("Arial", 28, FontStyle.Bold))
            using (Font smallFont = new Font("PMingLiU", 12, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
            {
                string scoreText = score.ToString();
                SizeF scoreSize = g.MeasureString(scoreText, scoreFont);
                float scoreX = (ClientSize.Width - scoreSize.Width) / 2;
                g.DrawString(scoreText, scoreFont, shadowBrush, scoreX + 3, 18);
                g.DrawString(scoreText, scoreFont, textBrush, scoreX, 15);

                string hint = "專注越高小鳥越上升    專注度: " + Convert.ToInt32(CLS_DATA.fAtt) + "    Best: " + bestScore;
                g.DrawString(hint, smallFont, shadowBrush, 17, 17);
                g.DrawString(hint, smallFont, textBrush, 15, 15);
            }
        }

        void DrawGameOver(Graphics g)
        {
            Rectangle panel = new Rectangle(ClientSize.Width / 2 - 170, ClientSize.Height / 2 - 90, 340, 180);
            using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
            using (Pen panelPen = new Pen(Color.FromArgb(54, 115, 136), 3))
            using (Font titleFont = new Font("Arial", 26, FontStyle.Bold))
            using (Font textFont = new Font("PMingLiU", 15, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(40, 84, 99)))
            {
                g.FillRectangle(panelBrush, panel);
                g.DrawRectangle(panelPen, panel);

                DrawCenteredText(g, "GAME OVER", titleFont, titleBrush, panel.Top + 25);
                DrawCenteredText(g, "分數：" + score + "    最高：" + bestScore, textFont, titleBrush, panel.Top + 86);
                DrawCenteredText(g, "按 Enter / Space / 滑鼠重新開始", textFont, titleBrush, panel.Top + 122);
            }
        }

        void DrawCenteredText(Graphics g, string text, Font font, Brush brush, int y)
        {
            SizeF size = g.MeasureString(text, font);
            float x = (ClientSize.Width - size.Width) / 2;
            g.DrawString(text, font, brush, x, y);
        }

        private void trackBarPipeGap_ValueChanged(object sender, EventArgs e)
        {
            pipeGap = trackBarPipeGap.Value;
            UpdatePipeGapText();
        }

        private void trackBarPipeSpacing_ValueChanged(object sender, EventArgs e)
        {
            pipeSpacing = trackBarPipeSpacing.Value;
            UpdatePipeSpacingText();
        }

        void UpdatePipeGapText()
        {
            labelPipeGap.Text = "水管高度：" + pipeGap;
        }

        void UpdatePipeSpacingText()
        {
            labelPipeSpacing.Text = "水管間距：" + pipeSpacing;
        }
    }
}
