using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FirstChart
{
    public partial class FormGame3 : Form
    {
        readonly CLS_DATA clsData = new CLS_DATA();
        readonly List<Button> listBtn = new List<Button>();
        readonly Random random = new Random();
        readonly Timer flipBackTimer = new Timer();

        readonly string[] cardTexts =
        {
            "蘋果", "魚", "米", "茶", "鍋", "碗",
            "青菜", "雞蛋", "雨傘", "藥盒", "鑰匙", "杯子"
        };

        Button firstCard;
        Button secondCard;
        int iTimer = 0;
        int matchedCards = 0;
        bool gameRunning = false;
        bool waitingForFlipBack = false;

        public FormGame3()
        {
            InitializeComponent();

            DoubleBuffered = true;
            flipBackTimer.Interval = 850;
            flipBackTimer.Tick += flipBackTimer_Tick;
        }

        private void FormGame3_Load(object sender, EventArgs e)
        {
            Text = "模組二：情境式記憶卡";
            BackColor = Color.FromArgb(248, 244, 232);

            listBtn.Add(btn1);
            listBtn.Add(btn2);
            listBtn.Add(btn3);
            listBtn.Add(btn4);
            listBtn.Add(btn5);
            listBtn.Add(btn6);
            listBtn.Add(btn7);
            listBtn.Add(btn8);
            listBtn.Add(btn9);
            listBtn.Add(btn10);
            listBtn.Add(btn11);
            listBtn.Add(btn12);
            listBtn.Add(btn13);
            listBtn.Add(btn14);
            listBtn.Add(btn15);
            listBtn.Add(btn16);
            listBtn.Add(btn17);
            listBtn.Add(btn18);
            listBtn.Add(btn19);
            listBtn.Add(btn20);
            listBtn.Add(btn21);
            listBtn.Add(btn22);
            listBtn.Add(btn23);
            listBtn.Add(btn24);
            listBtn.Add(btn25);

            StyleTrainingScreen();
            ResetCards();
        }

        private void FormGame3_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Enabled = false;
            flipBackTimer.Enabled = false;
            CLS_DATA.bRecording = false;
        }

        void StyleTrainingScreen()
        {
            label1.Text = "專注度";
            label2.Text = "秒數";
            label4.Text = "專注平均";
            labelSec.Text = "0";
            labelAtt.Text = "0";
            labelAttAvg.Text = "-";
            btnStart.Text = "開始";
            buttonSaveFile.Text = "存檔";
            labelHint.Text =
                "情境式記憶卡：" + Environment.NewLine +
                "先記住市場與廚房物品的位置，再翻出相同配對。" + Environment.NewLine +
                "訓練短期記憶、視覺空間認知，並記錄思考時的專注波動。";

            label1.ForeColor = Color.FromArgb(79, 62, 42);
            label2.ForeColor = Color.FromArgb(79, 62, 42);
            label4.ForeColor = Color.FromArgb(79, 62, 42);
            labelHint.ForeColor = Color.FromArgb(79, 62, 42);
            btnStart.BackColor = Color.FromArgb(239, 177, 83);
            buttonSaveFile.BackColor = Color.FromArgb(109, 164, 190);
            btnStart.ForeColor = Color.White;
            buttonSaveFile.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            buttonSaveFile.FlatStyle = FlatStyle.Flat;

            for (int i = 0; i < listBtn.Count; i++)
            {
                listBtn[i].Font = new Font("PMingLiU", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(136)));
                listBtn[i].BackColor = Color.FromArgb(188, 126, 72);
                listBtn[i].ForeColor = Color.White;
                listBtn[i].FlatStyle = FlatStyle.Flat;
                listBtn[i].FlatAppearance.BorderColor = Color.FromArgb(117, 73, 44);
                listBtn[i].FlatAppearance.BorderSize = 2;
            }
        }

        void ResetCards()
        {
            gameRunning = false;
            waitingForFlipBack = false;
            firstCard = null;
            secondCard = null;
            matchedCards = 0;
            iTimer = 0;
            labelSec.Text = "0";
            labelAttAvg.Text = "-";

            for (int i = 0; i < listBtn.Count; i++)
            {
                listBtn[i].Tag = null;
                listBtn[i].Text = "?";
                listBtn[i].Enabled = false;
                listBtn[i].BackColor = Color.FromArgb(188, 126, 72);
                listBtn[i].ForeColor = Color.White;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            StartMemoryGame();
        }

        void StartMemoryGame()
        {
            List<int> values = new List<int>();
            for (int i = 1; i <= cardTexts.Length; i++)
            {
                values.Add(i);
                values.Add(i);
            }
            values.Add(0);

            for (int i = values.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = values[i];
                values[i] = values[j];
                values[j] = temp;
            }

            matchedCards = 0;
            firstCard = null;
            secondCard = null;
            waitingForFlipBack = false;
            iTimer = 0;
            labelSec.Text = "0";
            labelAttAvg.Text = "-";

            for (int i = 0; i < listBtn.Count; i++)
            {
                listBtn[i].Tag = values[i];
                listBtn[i].Text = "?";
                listBtn[i].Enabled = true;
                listBtn[i].BackColor = Color.FromArgb(188, 126, 72);
                listBtn[i].ForeColor = Color.White;
            }

            gameRunning = true;
            timer1.Enabled = true;
            CLS_DATA.listRaw.Clear();
            CLS_DATA.bRecording = true;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (!gameRunning || waitingForFlipBack)
                return;

            Button card = (Button)sender;
            if (!card.Enabled || card == firstCard)
                return;

            RevealCard(card);

            int value = Convert.ToInt32(card.Tag);
            if (value == 0)
            {
                card.Enabled = false;
                card.BackColor = Color.FromArgb(150, 172, 120);
                matchedCards++;
                CheckGameFinished();
                return;
            }

            if (firstCard == null)
            {
                firstCard = card;
                return;
            }

            secondCard = card;
            if (Convert.ToInt32(firstCard.Tag) == Convert.ToInt32(secondCard.Tag))
            {
                firstCard.Enabled = false;
                secondCard.Enabled = false;
                firstCard.BackColor = Color.FromArgb(93, 168, 101);
                secondCard.BackColor = Color.FromArgb(93, 168, 101);
                matchedCards += 2;
                firstCard = null;
                secondCard = null;
                CheckGameFinished();
            }
            else
            {
                waitingForFlipBack = true;
                flipBackTimer.Start();
            }
        }

        void RevealCard(Button card)
        {
            int value = Convert.ToInt32(card.Tag);
            card.Text = value == 0 ? "休息" : cardTexts[value - 1];
            card.BackColor = Color.FromArgb(255, 248, 216);
            card.ForeColor = Color.FromArgb(76, 50, 35);
        }

        void HideCard(Button card)
        {
            card.Text = "?";
            card.BackColor = Color.FromArgb(188, 126, 72);
            card.ForeColor = Color.White;
        }

        void flipBackTimer_Tick(object sender, EventArgs e)
        {
            flipBackTimer.Stop();
            if (firstCard != null)
                HideCard(firstCard);
            if (secondCard != null)
                HideCard(secondCard);

            firstCard = null;
            secondCard = null;
            waitingForFlipBack = false;
        }

        void CheckGameFinished()
        {
            if (matchedCards < listBtn.Count)
                return;

            gameRunning = false;
            timer1.Enabled = false;
            CLS_DATA.bRecording = false;
            clsData.GetAverage();
            labelAttAvg.Text = string.Format("{0:0}", CLS_DATA.dAttAvg);
            labelHint.Text =
                "完成！這次訓練共花 " + iTimer + " 秒。" + Environment.NewLine +
                "可以按 [存檔] 保留腦波紀錄，或按 [開始] 再練一次。";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            iTimer++;
            labelSec.Text = iTimer.ToString();

            labelAtt.Text = string.Format("{0:0}", CLS_DATA.fAtt);
            int iAttention = Convert.ToInt32(CLS_DATA.fAtt);
            if (iAttention < progressBarAtt.Minimum)
                iAttention = progressBarAtt.Minimum;
            else if (iAttention > progressBarAtt.Maximum)
                iAttention = progressBarAtt.Maximum;
            progressBarAtt.Value = iAttention;
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "csv files|*.csv";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                clsData.WriteFile(saveFileDialog.FileName);
            }
        }
    }
}
