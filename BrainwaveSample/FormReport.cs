using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Visifire.Gauges;
using Visifire.Charts;
using System.Windows.Controls;
using System.Drawing.Printing;
using System.IO;
using Org.Vesic.WinForms;

namespace FirstChart
{
    public partial class Form2 : Form
    {        
        CLS_Fatigue clsFatigue = new CLS_Fatigue();//###001疲勞新演算法

        double[] Relax = new double[4];
        public static bool bAdult = false;

        string strTmpFile;
        string strUserPath;

        public Form2()
        {
            InitializeComponent();

            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            strUserPath = path + @"\BrainwaveSystem";
            strTmpFile = strUserPath + @"\tmp.jpg";
            if (!File.Exists(strTmpFile))
                System.IO.Directory.CreateDirectory(strUserPath);
        }

        private void Form2_Load(object sender, EventArgs e)
		{

            string time = DateTime.Now.ToShortDateString();
            label_Date.Text = "日期 :  " + time.ToString();// +"  " + "\n測驗計時：";
            //label2.Text += Form1.F2sw;
           
            //以下是能量指數
            CreateChart3();
            Form1.A_total = 0;
            Form1.A_total = Form1.co1 + Form1.co2 + Form1.co3 + Form1.co4;
            Form1.r1 = Form1.co1 / Form1.A_total * 100; Form1.r2 = Form1.co2 / Form1.A_total * 100; Form1.r3 = Form1.co3 / Form1.A_total * 100; Form1.r4 = Form1.co4 / Form1.A_total * 100;
            double r11 = Math.Round(Form1.r1, 0); double r22 = Math.Round(Form1.r2, 0); double r33 = Math.Round(Form1.r3, 0); double r44 = Math.Round(Form1.r4, 0); double aa = Math.Round(Form1.a, 0);

            Form1.R[0] = r11; Form1.R[1] = r22; Form1.R[2] = r33; Form1.R[3] = r44;

            Form1.r[0] = Form1.r1; Form1.r[1] = Form1.r2; Form1.r[2] = Form1.r3; Form1.r[3] = Form1.r4;
            labAtt.Text = "專注指數：" + Math.Round(Form1.F2a, 0);
            //raw data
            CreateChart2();
            
            //以下是壓力指數
            CreateChart4();
            Form1.M_total = 0;
            Form1.M_total = Form1.mo1 + Form1.mo2 + Form1.mo3 + Form1.mo4;
            Form1.m1 = Form1.mo1 / Form1.M_total * 100; Form1.m2 = Form1.mo2 / Form1.M_total * 100; Form1.m3 = Form1.mo3 / Form1.M_total * 100; Form1.m4 = Form1.mo4 / Form1.M_total * 100;
            double m11 = Math.Round(Form1.m1, 0); double m22 = Math.Round(Form1.m2, 0); double m33 = Math.Round(Form1.m3, 0); double m44 = Math.Round(Form1.m4, 0); double bb = Math.Round(100 - Form1.b, 0);

            Form1.MM[0] = m11; Form1.MM[1] = m22; Form1.MM[1] = m22; Form1.MM[2] = m33; Form1.MM[3] = Form1.m4;

            Form1.med[0] = Form1.m1; Form1.med[1] = Form1.m2; Form1.med[2] = Form1.m3; Form1.med[3] = Form1.m4;
            labPrs.Text = "壓力指數：" + (100 - Math.Round(Form1.F2b, 0));
            float Pressure = (100 - Form1.b), Energy = Form1.a;

            //以下為放鬆指數
            Relax[0] = Form1.ro1; Relax[1] = Form1.ro2; Relax[2] = Form1.ro3; Relax[3] = Form1.ro4;
            CreateChart9();
            //以下為放鬆
            label_Meditation.Text = "放鬆指數：" + Math.Round(Form1.F2b, 0).ToString();
            CreateChart7();

            //以下為身體能量(疲勞)//活力
            //@@ label19.Text = "評分：" + Math.Round(Form1.F2d, 0).ToString();
            label_Fatigue.Text = "疲勞指數：" + Math.Round(clsFatigue.GetFatigue(), 0).ToString();//###001 疲勞新演算法
            CreateChart8();
            //以下為睡眠品質
            label_SleepQuality.Text = "睡眠品質指數：" + Math.Round(Form1.SQ2, 0).ToString();
            CreateChart1();

            if (bAdult)
            {
                checkBox_Adult.Checked = true;
                checkBox_Children.Checked = false;
            }
            else
            {
                checkBox_Adult.Checked = false;
                checkBox_Children.Checked = true;
            }
        }
        public void CreateChart1()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;

            NeedleIndicator indicator = new NeedleIndicator();

            indicator.Value = Form1.SQ2;

            gauge.Indicators.Add(indicator);

           elementHost1.Child = gauge;
        }
        public void CreateChart8()//前測報告
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;

            NeedleIndicator indicator = new NeedleIndicator();

			indicator.Value = clsFatigue.GetFatigue();//F2d; //###001 疲勞新演算法

            gauge.Indicators.Add(indicator);

            elementHost8.Child = gauge;
        }
        public void CreateChart7()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;

            NeedleIndicator indicator = new NeedleIndicator();

            indicator.Value = Form1.F2b;

            gauge.Indicators.Add(indicator);

            elementHost7.Child = gauge;
        }
        public void CreateChart4()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;

            NeedleIndicator indicator = new NeedleIndicator();

            indicator.Value = 100 - Form1.F2b;

            gauge.Indicators.Add(indicator);

            elementHost4.Child = gauge;
        }

        public void CreateChart9()
        {
            Chart chart = new Chart();
            chart.Width = 500;
            chart.Height = 300;
            chart.AnimationEnabled = false;

            Title title = new Title();

            title.Text = "專注力指數分佈";

            chart.Titles.Add(title);

            DataSeries dataSeries = new DataSeries();

            dataSeries.RenderAs = RenderAs.Pie;

            DataPoint dataPoint;
            Form1.str_Pie2[0] = "0-40"; 
            Form1.str_Pie2[1] = "41-60"; 
            Form1.str_Pie2[2] = "61-80"; 
            Form1.str_Pie2[3] = "81-100";
            for (int i = 0; i < 4; i++)
            {
                dataPoint = new DataPoint();
                dataPoint.YValue = Form1.F2co[i];
                dataPoint.AxisXLabel = Form1.str_Pie2[i];

                dataSeries.DataPoints.Add(dataPoint);
            }

            chart.Series.Add(dataSeries);
            chart.Rendered += new EventHandler(chart_Rendered);
            piechartAttDistribution.Child = chart;
        }
        public void CreateChart3()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;

            NeedleIndicator indicator = new NeedleIndicator();

            indicator.Value = Form1.F2a;

            gauge.Indicators.Add(indicator);
            elementHost3.Child = gauge;
        }

        void chart_Rendered(object sender, EventArgs e)
        {
            var c = sender as Chart;
            var legend = c.Legends[0];
            var root = legend.Parent as Grid;
            root.Children.RemoveAt(10);
            root.Children.RemoveAt(9);
        }
        private void CreateChart2()
        {
            Chart chart = new Chart();

            chart.Width = 500;
            chart.Height = 300;

            Title title = new Title();
            chart.AnimationEnabled = true;


            chart.ScrollingEnabled = false;//可縮放
            //chart.ShadowEnabled = false;

            chart.ZoomingEnabled = true;//可縮放
            title.Text = "ESENSE CHART";
            chart.Titles.Add(title);


            for (Int32 j = 0; j < 1; j++)
            {
                DataSeries ds = new DataSeries();
                DataSeries ds2 = new DataSeries();
                DataSeries ds3 = new DataSeries();
                DataSeries ds4 = new DataSeries();

                Axis AxisMaximum = new Axis();
                AxisMaximum.AxisMaximum = "100";
                chart.AxesY.Add(AxisMaximum);

                Axis xtitle = new Axis();
                xtitle.Title = "Time (seconds)";
                chart.AxesX.Add(xtitle);


                chart.ScrollingEnabled = false;
                ds3.LegendText = "專注力";
                ds.LegendText = "壓力";
                ds4.LegendText = "放鬆";
                ds.RenderAs = RenderAs.Line;
                ds2.RenderAs = RenderAs.Line;
                ds3.RenderAs = RenderAs.Line;
                ds4.RenderAs = RenderAs.Line;
                ds3.ColorSet = "VisiRed";
                ds.ColorSet = "VisiBlue";
                ds4.ColorSet = "VisiGreen";

                Random rand = new Random();
       
                    for (Int32 i = 0; i < Form1.finalcount; i++)
                    {
                        DataPoint dp = new DataPoint();
                        DataPoint dp2 = new DataPoint();
                        DataPoint dp3 = new DataPoint();
                        DataPoint dp4 = new DataPoint();
                        if (Form1.M[i] == 100) dp.YValue = 0;
                        else dp.YValue = Form1.F2M[i];

                        dp3.YValue = Form1.F2A[i];

                        dp4.YValue = Form1.F2P[i];
                        ds3.ColorSet = "VisiRed";
                        ds.ColorSet = "VisiBlue";
                        ds4.ColorSet = "VisiGreen";
                        ds.DataPoints.Add(dp);
                        ds3.DataPoints.Add(dp3);
                        ds2.DataPoints.Add(dp2);
                        ds4.DataPoints.Add(dp4);
                    }
       
                chart.Rendered += new EventHandler(chart_Rendered);
                chart.Series.Add(ds3);
                chart.Series.Add(ds);
                chart.Series.Add(ds4);
            }
            chart.Rendered += new EventHandler(chart_Rendered);
            elementHost2.Child = chart;
        }
        //===============================================
        //===============================================
        private void btn_print_Click(object sender, EventArgs e)
        {
            //要先產生影像，再存檔，不然會把操作過程的畫面都copy進去
            Bitmap bmpDrawingSurface;
            Rectangle screenRec = RectangleToScreen(ClientRectangle);
            Size size = new Size(ClientSize.Width, ClientSize.Height);
            bmpDrawingSurface = new Bitmap(ClientSize.Width, ClientSize.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Graphics gfxScreenshot = Graphics.FromImage(bmpDrawingSurface);
            gfxScreenshot.CopyFromScreen(screenRec.Left, screenRec.Top, 0, 0, size, CopyPixelOperation.SourceCopy);

            try
            {
                //if (System.IO.File.Exists(strTmpFile))
                //    System.IO.File.Delete(strTmpFile);
                bmpDrawingSurface.Save(strTmpFile, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            catch (Exception ex)
            {
                string str = ex.ToString();
                //Close();
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PD_PrintPage);
            //printDoc.DocumentName = "Print Document";
            printDialog1.Document = printDoc;
            printDialog1.AllowSelection = true;
            //printDialog1.AllowSomePages = true;
            if (printDialog1.ShowDialog() == DialogResult.OK)
                printDoc.Print();
        }
        //===============================================
        void PD_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap objDrawingSurface;

            Rectangle screenRec = RectangleToScreen(ClientRectangle);
            Size size = new Size(ClientSize.Width, ClientSize.Height);

            objDrawingSurface = new Bitmap(ClientSize.Width, ClientSize.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Graphics gfxScreenshot = Graphics.FromImage(objDrawingSurface);
            gfxScreenshot.CopyFromScreen(screenRec.Left, screenRec.Top, 0, 0, size,
                CopyPixelOperation.SourceCopy);

            Point p = new Point(0, 0);
            e.Graphics.DrawImage(objDrawingSurface, p);
        }
        //===============================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            //要先產生影像，再存檔，不然會把操作過程的畫面都copy進去
            Bitmap bmpDrawingSurface;
            Rectangle screenRec = RectangleToScreen(ClientRectangle);
            Size size = new Size(ClientSize.Width, ClientSize.Height);
            bmpDrawingSurface = new Bitmap(ClientSize.Width, ClientSize.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Graphics gfxScreenshot = Graphics.FromImage(bmpDrawingSurface);
            gfxScreenshot.CopyFromScreen(screenRec.Left, screenRec.Top, 0, 0, size, CopyPixelOperation.SourceCopy);

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "JPG Files (*.JPG) |*.JPG";
            sfd.Title = "另存報表";
            if (sfd.ShowDialog() == DialogResult.OK)
                bmpDrawingSurface.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
        }
        //===============================================
        private void btnNext_Click(object sender, EventArgs e)
        {

            Form4 fm4 = new Form4();
            fm4.Show();

            //this.Close();
        }

        private void checkBox_Adult_Click(object sender, EventArgs e)
        {
            checkBox_Adult.Checked = true;
            checkBox_Children.Checked = false;
            bAdult = true;
        }

        private void checkBox_Children_Click(object sender, EventArgs e)
        {
            checkBox_Adult.Checked = false;
            checkBox_Children.Checked = true;
            bAdult = false;
        }

        private void checkBox_Female_Click(object sender, EventArgs e)
        {
            checkBox_Female.Checked = true;
            checkBox_Male.Checked = false;
        }

        private void checkBox_Male_Click(object sender, EventArgs e)
        {
            checkBox_Female.Checked = false;
            checkBox_Male.Checked = true;
        }     
    }
}
