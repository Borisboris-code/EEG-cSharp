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
//using Org.Vesic.WinForms;

namespace FirstChart
{
    public partial class FormIndexReport_Taitung : Form
    {
        CLS_DATA clsData = new CLS_DATA();
        CLS_VISIFIRE clsVisifire = new CLS_VISIFIRE();
        CLS_CHARTDIRECTOR clsChartDirector = new CLS_CHARTDIRECTOR();


        double[] dRelax = new double[4];
        public static bool bAdult = false;

        string strTmpFile;
        string strUserPath;


        //
        bool bStart = false;
        double dOrgW, dOrgH;
        Font fontSmall, fontBig;
        double dChartLineX, dChartLineY, dChartLineW, dChartLineH;
        double dChartAttX, dChartAttY, dChartAttW, dChartAttH;
        double dChartMedX, dChartMedY, dChartMedW, dChartMedH;
        double dPressureX, dPressureY, dPressureW, dPressureH;
        double dFatigueX, dFatigueY, dFatigueW, dFatigueH;
        double dSleepX, dSleepY, dSleepW, dSleepH;
        double dPictureBoxLogoX, dPictureBoxLogoY, dPictureBoxLogoW, dPictureBoxLogoH;
        double dLabelDateX, dLabelDateY, dLabelDateW, dLabelDateH;
        double dCBoxFemaleX, dCBoxFemaleY, dCBoxFemaleW, dCBoxFemaleH;
        double dCBoxMaleX, dCBoxMaleY, dCBoxMaleW, dCBoxMaleH;
        double dLableAgeX, dLableAgeY, dLableAgeW, dLableAgeH;
        double dTextBoxAgeX, dTextBoxAgeY, dTextBoxAgeW, dTextBoxAgeH;
        double dLableNameX, dLableNameY, dLableNameW, dLableNameH;
        double dTextBoxNameX, dTextBoxNameY, dTextBoxNameW, dTextBoxNameH;
        double dLabelTestItemX, dLabelTestItemY, dLabelTestItemW, dLabelTestItemH;
        double dTextBoxTestItemX, dTextBoxTestItemY, dTextBoxTestItemW, dTextBoxTestItemH;
        double dCBoxAdultX, dCBoxAdultY, dCBoxAdultW, dCBoxAdultH;
        double dCBoxChildX, dCBoxChildY, dCBoxChildW, dCBoxChildH;
        double dBtnShowX, dBtnShowY, dBtnShowW, dBtnShowH;
        double dBtnSaveX, dBtnSaveY, dBtnSaveW, dBtnSaveH;
        double dBtnPrintX, dBtnPrintY, dBtnPrintW, dBtnPrintH;
        double dLabelAttX, dLabelAttY, dLabelAttW, dLabelAttH;
        double dLabelMedX, dLabelMedY, dLabelMedW, dLabelMedH;
        double dLabelPressureX, dLabelPressureY, dLabelPressureW, dLabelPressureH;
        double dLabelFatigueX, dLabelFatigueY, dLabelFatigueW, dLabelFatigueH;
        double dLabelSleepX, dLabelSleepY, dLabelSleepW, dLabelSleepH;


        //-----------------------------------------------
        public FormIndexReport_Taitung()
        {
            InitializeComponent();

            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            strUserPath = path + @"\BrainwaveSystem";
            strTmpFile = strUserPath + @"\tmp.jpg";
            if (!File.Exists(strTmpFile))
                System.IO.Directory.CreateDirectory(strUserPath);

            GetOrgLocationSize();
        }
        //-----------------------------------------------
        private void FormIndexReport_Load(object sender, EventArgs e)
        {
            string time = DateTime.Now.ToShortDateString();
            label_Date.Text = "日期 :  " + time.ToString();// +"  " + "\n測驗計時：";            

            CreateChartBrainwaveLine();

            labAtt.Text = "專注指數：" + clsData.giAttAvg();
            CreateChartAtt();

            label_Meditation.Text = "放鬆指數：" + clsData.giMedAvg();
            CreateChartMeditation();

            labPressure.Text = "壓力指數：" + (100 - clsData.giMedAvg());
            CreateChartPressure();

            label_Fatigue.Text = "疲勞指數：" + clsData.giFatigue();
            CreateChartFatigue();

            label_SleepQuality.Text = "睡眠品質指數：" + clsData.giSleepQuality();
            CreateChartSleepQuality();

            //att 圓餅圖
            //CreatePiechartAttentionDistribution();
            viewerAtt.Chart =
                clsChartDirector.DrawPieChart(286, 286, clsData.dRx(), 1, clsData.gdAttDistribution());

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
        //-----------------------------------------------
        private void FormIndexReport_FormClosing(object sender, FormClosingEventArgs e)
        {

        }
        //-----------------------------------------------
        private void FormIndexReport_Resize(object sender, EventArgs e)
        {
            ResizeAllControl();
        }
        //=============================================================================
        void GetOrgLocationSize()
        {
            dOrgW = ClientSize.Width; dOrgH = ClientSize.Height;

            dChartLineX = chartLine.Location.X; dChartLineY = chartLine.Location.Y;
            dChartLineW = chartLine.Size.Width; dChartLineH = chartLine.Size.Height;
            dChartAttX = chartAtt.Location.X; dChartAttY = chartAtt.Location.Y;
            dChartAttW = chartAtt.Size.Width; dChartAttH = chartAtt.Size.Height;

            dChartMedX = chartMeditation.Location.X; dChartMedY = chartMeditation.Location.Y;
            dChartMedW = chartMeditation.Size.Width; dChartMedH = chartMeditation.Size.Height;

            dPressureX = chartPressure.Location.X; dPressureY = chartPressure.Location.Y;
            dPressureW = chartPressure.Size.Width; dPressureH = chartPressure.Size.Height;

            dFatigueX = chartFatigue.Location.X; dFatigueY = chartFatigue.Location.Y;
            dFatigueW = chartFatigue.Size.Width; dFatigueH = chartFatigue.Size.Height;

            dSleepX = chartSleepQuality.Location.X; dSleepY = chartSleepQuality.Location.Y;
            dSleepW = chartSleepQuality.Size.Width; dSleepH = chartSleepQuality.Size.Height;

            dPictureBoxLogoX = pictureBoxLogo.Location.X; dPictureBoxLogoY = pictureBoxLogo.Location.Y;
            dPictureBoxLogoW = pictureBoxLogo.Size.Width; dPictureBoxLogoH = pictureBoxLogo.Size.Height;

            dLabelDateX = label_Date.Location.X; dLabelDateY = label_Date.Location.Y;
            dLabelDateW = label_Date.Size.Width; dLabelDateH = label_Date.Size.Height;

            dCBoxFemaleX = checkBox_Female.Location.X; dCBoxFemaleY = checkBox_Female.Location.Y;
            dCBoxFemaleW = checkBox_Female.Size.Width; dCBoxFemaleH = checkBox_Female.Size.Height;

            dCBoxMaleX = checkBox_Male.Location.X; dCBoxMaleY = checkBox_Male.Location.Y;
            dCBoxMaleW = checkBox_Male.Size.Width; dCBoxMaleH = checkBox_Male.Size.Height;

            dLableAgeX = labelAge.Location.X; dLableAgeY = labelAge.Location.Y;
            dLableAgeW = labelAge.Size.Width; dLableAgeH = labelAge.Size.Height;

            dTextBoxAgeX = textBoxAge.Location.X; dTextBoxAgeY = textBoxAge.Location.Y;
            dTextBoxAgeW = textBoxAge.Size.Width; dTextBoxAgeH = textBoxAge.Size.Height;

            dLableNameX = labelName.Location.X; dLableNameY = labelName.Location.Y;
            dLableNameW = labelName.Size.Width; dLableNameH = labelName.Size.Height;

            dTextBoxNameX = textBoxName.Location.X; dTextBoxNameY = textBoxName.Location.Y;
            dTextBoxNameW = textBoxName.Size.Width; dTextBoxNameH = textBoxName.Size.Height;

            dLabelTestItemX = labelTestItem.Location.X; dLabelTestItemY = labelTestItem.Location.Y;
            dLabelTestItemW = labelTestItem.Size.Width; dLabelTestItemH = labelTestItem.Size.Height;

            dTextBoxTestItemX = textBoxTestItem.Location.X; dTextBoxTestItemY = textBoxTestItem.Location.Y;
            dTextBoxTestItemW = textBoxTestItem.Size.Width; dTextBoxTestItemH = textBoxTestItem.Size.Height;

            dCBoxAdultX = checkBox_Adult.Location.X; dCBoxAdultY = checkBox_Adult.Location.Y;
            dCBoxAdultW = checkBox_Adult.Size.Width; dCBoxAdultH = checkBox_Adult.Size.Height;

            dCBoxChildX = checkBox_Children.Location.X; dCBoxChildY = checkBox_Children.Location.Y;
            dCBoxChildW = checkBox_Children.Size.Width; dCBoxChildH = checkBox_Children.Size.Height;

            dBtnShowX = btnShow.Location.X; dBtnShowY = btnShow.Location.Y;
            dBtnShowW = btnShow.Size.Width; dBtnShowH = btnShow.Size.Height;

            dBtnSaveX = btnSave.Location.X; dBtnSaveY = btnSave.Location.Y;
            dBtnSaveW = btnSave.Size.Width; dBtnSaveH = btnSave.Size.Height;

            dBtnPrintX = btnPrint.Location.X; dBtnPrintY = btnPrint.Location.Y;
            dBtnPrintW = btnPrint.Size.Width; dBtnPrintH = btnPrint.Size.Height;

            dLabelAttX = labAtt.Location.X; dLabelAttY = labAtt.Location.Y;
            dLabelAttW = labAtt.Size.Width; dLabelAttH = labAtt.Size.Height;

            dLabelMedX = label_Meditation.Location.X; dLabelMedY = label_Meditation.Location.Y;
            dLabelMedW = label_Meditation.Size.Width; dLabelMedH = label_Meditation.Size.Height;

            dLabelPressureX = labPressure.Location.X; dLabelPressureY = labPressure.Location.Y;
            dLabelPressureW = labPressure.Size.Width; dLabelPressureH = labPressure.Size.Height;

            dLabelFatigueX = label_Fatigue.Location.X; dLabelFatigueY = label_Fatigue.Location.Y;
            dLabelFatigueW = label_Fatigue.Size.Width; dLabelFatigueH = label_Fatigue.Size.Height;

            dLabelSleepX = label_SleepQuality.Location.X; dLabelSleepY = label_SleepQuality.Location.Y;
            dLabelSleepW = label_SleepQuality.Size.Width; dLabelSleepH = label_SleepQuality.Size.Height;

            fontSmall = label_Date.Font;
            fontBig = labAtt.Font;

            bStart = true;
        }
        //-----------------------------------------------
        public double dRx, dRy;
        void ResizeAllControl()
        {
            if (!bStart)
                return;

            dRx = (double)ClientSize.Width / dOrgW; dRy = (double)ClientSize.Height / dOrgH;
            clsData.Setdrx(dRx);

            if (dRx <= 0 || dRy <= 0) //如果按了螢幕右下角的"顯示桌面"，dRx會變成0
                return;

            chartLine.Location = new Point(Convert.ToInt32(dChartLineX * dRx), Convert.ToInt32(dChartLineY * dRy));
            chartLine.Size = new Size(Convert.ToInt32(dChartLineW * dRx), Convert.ToInt32(dChartLineH * dRy));

            chartAtt.Location = new Point(Convert.ToInt32(dChartAttX * dRx), Convert.ToInt32(dChartAttY * dRy));
            chartAtt.Size = new Size(Convert.ToInt32(dChartAttW * dRx), Convert.ToInt32(dChartAttH * dRy));

            chartMeditation.Location = new Point(Convert.ToInt32(dChartMedX * dRx), Convert.ToInt32(dChartMedY * dRy));
            chartMeditation.Size = new Size(Convert.ToInt32(dChartMedW * dRx), Convert.ToInt32(dChartMedH * dRy));

            chartPressure.Location = new Point(Convert.ToInt32(dPressureX * dRx), Convert.ToInt32(dPressureY * dRy));
            chartPressure.Size = new Size(Convert.ToInt32(dPressureW * dRx), Convert.ToInt32(dPressureH * dRy));

            chartFatigue.Location = new Point(Convert.ToInt32(dFatigueX * dRx), Convert.ToInt32(dFatigueY * dRy));
            chartFatigue.Size = new Size(Convert.ToInt32(dFatigueW * dRx), Convert.ToInt32(dFatigueH * dRy));

            chartSleepQuality.Location = new Point(Convert.ToInt32(dSleepX * dRx), Convert.ToInt32(dSleepY * dRy));
            chartSleepQuality.Size = new Size(Convert.ToInt32(dSleepW * dRx), Convert.ToInt32(dSleepH * dRy));

            pictureBoxLogo.Location = new Point(Convert.ToInt32(dPictureBoxLogoX * dRx), Convert.ToInt32(dPictureBoxLogoY * dRy));
            pictureBoxLogo.Size = new Size(Convert.ToInt32(dPictureBoxLogoW * dRx), Convert.ToInt32(dPictureBoxLogoH * dRy));

            label_Date.Location = new Point(Convert.ToInt32(dLabelDateX * dRx), Convert.ToInt32(dLabelDateY * dRy));
            label_Date.Size = new Size(Convert.ToInt32(dLabelDateW * dRx), Convert.ToInt32(dLabelDateH * dRy));

            checkBox_Female.Location = new Point(Convert.ToInt32(dCBoxFemaleX * dRx), Convert.ToInt32(dCBoxFemaleY * dRy));
            checkBox_Female.Size = new Size(Convert.ToInt32(dCBoxFemaleW * dRx), Convert.ToInt32(dCBoxFemaleH * dRy));

            checkBox_Male.Location = new Point(Convert.ToInt32(dCBoxMaleX * dRx), Convert.ToInt32(dCBoxMaleY * dRy));
            checkBox_Male.Size = new Size(Convert.ToInt32(dCBoxMaleW * dRx), Convert.ToInt32(dCBoxMaleH * dRy));

            labelAge.Location = new Point(Convert.ToInt32(dLableAgeX * dRx), Convert.ToInt32(dLableAgeY * dRy));
            labelAge.Size = new Size(Convert.ToInt32(dLableAgeW * dRx), Convert.ToInt32(dLableAgeH * dRy));

            textBoxAge.Location = new Point(Convert.ToInt32(dTextBoxAgeX * dRx), Convert.ToInt32(dTextBoxAgeY * dRy));
            textBoxAge.Size = new Size(Convert.ToInt32(dTextBoxAgeW * dRx), Convert.ToInt32(dTextBoxAgeH * dRy));

            labelName.Location = new Point(Convert.ToInt32(dLableNameX * dRx), Convert.ToInt32(dLableNameY * dRy));
            labelName.Size = new Size(Convert.ToInt32(dLableNameW * dRx), Convert.ToInt32(dLableNameH * dRy));

            textBoxName.Location = new Point(Convert.ToInt32(dTextBoxNameX * dRx), Convert.ToInt32(dTextBoxNameY * dRy));
            textBoxName.Size = new Size(Convert.ToInt32(dTextBoxNameW * dRx), Convert.ToInt32(dTextBoxNameH * dRy));

            labelTestItem.Location = new Point(Convert.ToInt32(dLabelTestItemX * dRx), Convert.ToInt32(dLabelTestItemY * dRy));
            labelTestItem.Size = new Size(Convert.ToInt32(dLabelTestItemW * dRx), Convert.ToInt32(dLabelTestItemH * dRy));

            textBoxTestItem.Location = new Point(Convert.ToInt32(dTextBoxTestItemX * dRx), Convert.ToInt32(dTextBoxTestItemY * dRy));
            textBoxTestItem.Size = new Size(Convert.ToInt32(dTextBoxTestItemW * dRx), Convert.ToInt32(dTextBoxTestItemH * dRy));

            checkBox_Adult.Location = new Point(Convert.ToInt32(dCBoxAdultX * dRx), Convert.ToInt32(dCBoxAdultY * dRy));
            checkBox_Adult.Size = new Size(Convert.ToInt32(dCBoxAdultW * dRx), Convert.ToInt32(dCBoxAdultH * dRy));

            checkBox_Children.Location = new Point(Convert.ToInt32(dCBoxChildX * dRx), Convert.ToInt32(dCBoxChildY * dRy));
            checkBox_Children.Size = new Size(Convert.ToInt32(dCBoxChildW * dRx), Convert.ToInt32(dCBoxChildH * dRy));

            btnShow.Location = new Point(Convert.ToInt32(dBtnShowX * dRx), Convert.ToInt32(dBtnShowY * dRy));
            btnShow.Size = new Size(Convert.ToInt32(dBtnShowW * dRx), Convert.ToInt32(dBtnShowH * dRy));

            btnSave.Location = new Point(Convert.ToInt32(dBtnSaveX * dRx), Convert.ToInt32(dBtnSaveY * dRy));
            btnSave.Size = new Size(Convert.ToInt32(dBtnSaveW * dRx), Convert.ToInt32(dBtnSaveH * dRy));

            btnPrint.Location = new Point(Convert.ToInt32(dBtnPrintX * dRx), Convert.ToInt32(dBtnPrintY * dRy));
            btnPrint.Size = new Size(Convert.ToInt32(dBtnPrintW * dRx), Convert.ToInt32(dBtnPrintH * dRy));

            labAtt.Location = new Point(Convert.ToInt32(dLabelAttX * dRx), Convert.ToInt32(dLabelAttY * dRy));
            labAtt.Size = new Size(Convert.ToInt32(dLabelAttW * dRx), Convert.ToInt32(dLabelAttH * dRy));

            label_Meditation.Location = new Point(Convert.ToInt32(dLabelMedX * dRx), Convert.ToInt32(dLabelMedY * dRy));
            label_Meditation.Size = new Size(Convert.ToInt32(dLabelMedW * dRx), Convert.ToInt32(dLabelMedH * dRy));

            labPressure.Location = new Point(Convert.ToInt32(dLabelPressureX * dRx), Convert.ToInt32(dLabelPressureY * dRy));
            labPressure.Size = new Size(Convert.ToInt32(dLabelPressureW * dRx), Convert.ToInt32(dLabelPressureH * dRy));

            label_Fatigue.Location = new Point(Convert.ToInt32(dLabelFatigueX * dRx), Convert.ToInt32(dLabelFatigueY * dRy));
            label_Fatigue.Size = new Size(Convert.ToInt32(dLabelFatigueW * dRx), Convert.ToInt32(dLabelFatigueH * dRy));

            label_SleepQuality.Location = new Point(Convert.ToInt32(dLabelSleepX * dRx), Convert.ToInt32(dLabelSleepY * dRy));
            label_SleepQuality.Size = new Size(Convert.ToInt32(dLabelSleepW * dRx), Convert.ToInt32(dLabelSleepH * dRy));



            label_Date.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            checkBox_Female.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            checkBox_Male.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            labelAge.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            textBoxAge.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            labelName.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            textBoxName.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            labelTestItem.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            textBoxTestItem.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            checkBox_Adult.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));
            checkBox_Children.Font = new Font(fontSmall.FontFamily, Convert.ToInt32(fontSmall.Size * dRx));



            labAtt.Font = new Font(fontBig.FontFamily, Convert.ToInt32(fontBig.Size * dRx));
            label_Meditation.Font = new Font(fontBig.FontFamily, Convert.ToInt32(fontBig.Size * dRx));
            labPressure.Font = new Font(fontBig.FontFamily, Convert.ToInt32(fontBig.Size * dRx));
            label_Fatigue.Font = new Font(fontBig.FontFamily, Convert.ToInt32(fontBig.Size * dRx));
            label_SleepQuality.Font = new Font(fontBig.FontFamily, Convert.ToInt32(fontBig.Size * dRx));
        }
        //-----------------------------------------------
        public void CreateChartSleepQuality()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;
            NeedleIndicator indicator = new NeedleIndicator();
            indicator.Value = clsData.giSleepQuality();
            gauge.Indicators.Add(indicator);
           chartSleepQuality.Child = gauge;
        }
        //-----------------------------------------------
        public void CreateChartFatigue()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;
            NeedleIndicator indicator = new NeedleIndicator();
            indicator.Value = clsData.giFatigue();
            gauge.Indicators.Add(indicator);
            chartFatigue.Child = gauge;
        }
        //-----------------------------------------------
        public void CreateChartMeditation()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;
            NeedleIndicator indicator = new NeedleIndicator();
            indicator.Value = clsData.giMedAvg();
            gauge.Indicators.Add(indicator);
            chartMeditation.Child = gauge;
        }
        //-----------------------------------------------
        public void CreateChartPressure()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;
            NeedleIndicator indicator = new NeedleIndicator();
            indicator.Value = 100 - clsData.giMedAvg();
            gauge.Indicators.Add(indicator);
            chartPressure.Child = gauge;
        }
        //-----------------------------------------------
        public void CreatePiechartAttentionDistribution()
        {
            Chart chart = new Chart();
            chart.Width = 500;
            chart.Height = 300;
            chart.AnimationEnabled = false;
            /*
            Title title = new Title();
            title.Text = "專注力指數分佈";
            chart.Titles.Add(title);
            */
            DataSeries dataSeries = new DataSeries();
            dataSeries.RenderAs = RenderAs.Pie;

            DataPoint dataPoint;
            string[] strArr = new string[4];
            strArr[0] = "0-40";
            strArr[1] = "41-60";
            strArr[2] = "61-80";
            strArr[3] = "81-100";
            for (int i = 0; i < 4; i++)
            {
                dataPoint = new DataPoint();
                dataPoint.YValue = 25;
                dataPoint.AxisXLabel = strArr[i];

                dataSeries.DataPoints.Add(dataPoint);
            }

            chart.Series.Add(dataSeries);
            //chart.Rendered += new EventHandler(chart_Rendered);
            //piechartAttDistribution.Child = chart;
        }
        //-----------------------------------------------
        public void CreateChartAtt()
        {
            Gauge gauge = new Gauge();
            gauge.Width = 300;
            gauge.Height = 300;
            NeedleIndicator indicator = new NeedleIndicator();
            indicator.Value = clsData.giAttAvg();
            gauge.Indicators.Add(indicator);
            chartAtt.Child = gauge;
        }
        //-----------------------------------------------
        void chart_Rendered(object sender, EventArgs e)
        {
            var c = sender as Chart;
            var legend = c.Legends[0];
            var root = legend.Parent as Grid;
            root.Children.RemoveAt(10);
            root.Children.RemoveAt(9);
        }
        //-----------------------------------------------
        private void CreateChartBrainwaveLine()
        {
            chartLine.Child = clsVisifire.DrawLineChart(false, true);
        }
        //-----------------------------------------------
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
        //-----------------------------------------------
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
        //-----------------------------------------------
        private void checkBox_Adult_Click(object sender, EventArgs e)
        {
            checkBox_Adult.Checked = true;
            checkBox_Children.Checked = false;
            bAdult = true;
        }
        //-----------------------------------------------
        private void checkBox_Children_Click(object sender, EventArgs e)
        {
            checkBox_Adult.Checked = false;
            checkBox_Children.Checked = true;
            bAdult = false;
        }
        //-----------------------------------------------
        private void checkBox_Female_Click(object sender, EventArgs e)
        {
            checkBox_Female.Checked = true;
            checkBox_Male.Checked = false;
        }
        //-----------------------------------------------
        private void checkBox_Male_Click(object sender, EventArgs e)
        {
            checkBox_Female.Checked = false;
            checkBox_Male.Checked = true;
        }
        //-----------------------------------------------
        private void btnPrint_Click(object sender, EventArgs e)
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
        //-----------------------------------------------
        private void btnAnalyzingReport_Click(object sender, EventArgs e)
        {
            FormAnalyzingReport fm = new FormAnalyzingReport();
            fm.Show();
        }
        //-----------------------------------------------
        private void chartFatigue_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }
        
        //-----------------------------------------------
    }
}
