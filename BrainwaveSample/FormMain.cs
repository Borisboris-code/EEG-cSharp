using System;
using System.Windows.Forms;


namespace FirstChart
{
    public partial class FormMain : Form
    {
        CLS_BRAINWAVE clsBrainwave = new CLS_BRAINWAVE();

        //===============================================
        public FormMain()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        //===============================================
        private void FormMain_Load(object sender, EventArgs e)
        {
            clsBrainwave.Connect();
        }
        //=============================================================================
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            clsBrainwave.Disconnect();
        }
        //-----------------------------------------------
        private void timer1_Tick(object sender, EventArgs e)
        {

            if (!CLS_BRAINWAVE.bConnected)
                pictureBox_Signal.BackgroundImage = Properties.Resources.WIFI0;
            else if (CLS_BRAINWAVE.iGoodSignal < 20)
                pictureBox_Signal.BackgroundImage = Properties.Resources.WIFI1;
            else if (CLS_BRAINWAVE.iGoodSignal < 60)
                pictureBox_Signal.BackgroundImage = Properties.Resources.WIFI2;
            else if (CLS_BRAINWAVE.iGoodSignal < 90)
                pictureBox_Signal.BackgroundImage = Properties.Resources.WIFI3;
            else
                pictureBox_Signal.BackgroundImage = Properties.Resources.WIFI4;
        }
        //-----------------------------------------------
        private void btn_Game1_Click(object sender, EventArgs e)
        {
            FormGame1 fm = new FormGame1();
            fm.Owner = this;
            fm.ShowDialog();
        }
        //-----------------------------------------------
        private void btn_Game2_Click(object sender, EventArgs e)
        {
            FormGame2 fm = new FormGame2();
            fm.Owner = this;
            fm.ShowDialog();
        }
        //-----------------------------------------------
        private void btnChart_Click(object sender, EventArgs e)
        {
            FormChart fm = new FormChart();
            fm.Owner = this;
            fm.ShowDialog();
        }
        //-----------------------------------------------
        private void btnGame3_Click(object sender, EventArgs e)
        {
            FormGame3 fm = new FormGame3();
            fm.Owner = this;
            fm.ShowDialog();
        }
        //-----------------------------------------------
        private void btnFlappyBird_Click(object sender, EventArgs e)
        {
            FormFlappyBird fm = new FormFlappyBird();
            fm.Owner = this;
            fm.ShowDialog();
        }
        //-----------------------------------------------
    }
}
