using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace FirstChart
{
    public partial class FormChart : Form
    {
        int iSec = 0;
        Random clsRanom = new Random();

        Timer timer1Sec = new Timer();

        ChartArea chartAreaLine;
        Series seriesLineAtt = new Series();
        Series seriesLineMed = new Series();

        ChartArea chartAreaRadar;
        Series seriesRadar;

        ChartArea chartAreaColumn;
        Series seriesColumn;

        //===============================================
        public FormChart()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        //===============================================
        private void FormChart_Load(object sender, EventArgs e)
        {
            //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> line
            chartLine.ChartAreas.Clear();
            chartAreaLine = new ChartArea("ViewArea");
            //ChartArea chartArea = new ChartArea("ViewArea");
            chartAreaLine.AxisX.Minimum = 0; //X軸數值從0開始
            chartAreaLine.AxisX.ScaleView.Size = 10; //設定視窗範圍內一開始顯示多少點
            chartAreaLine.AxisX.Interval = 10;
            chartAreaLine.AxisX.IntervalAutoMode = IntervalAutoMode.FixedCount;
            //chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.All; //設定scrollbar
            chartAreaLine.AxisX.Title = "Time (秒)";
            //chartArea.AxisY.Title = "Y Axis";
            chartLine.ChartAreas.Add(chartAreaLine);


            seriesLineAtt.Name = "Attention";
            seriesLineAtt.ChartType = SeriesChartType.Line;
            seriesLineAtt.Color = System.Drawing.Color.Red;
            chartLine.Series.Add(seriesLineAtt);

            seriesLineMed.Name = "Meditation";
            seriesLineMed.ChartType = SeriesChartType.Line;
            seriesLineMed.Color = System.Drawing.Color.Green;
            chartLine.Series.Add(seriesLineMed);

            //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> radar
            chartRadar.ChartAreas.Clear();
            chartAreaRadar = new ChartArea("ViewArea");
            chartAreaRadar.Position = new ElementPosition(0, 0, 100, 100);
            chartAreaRadar.AxisY.Maximum = 100;
            chartRadar.ChartAreas.Add(chartAreaRadar);

            // Create Series
            seriesRadar = new Series("");
            seriesRadar.ChartType = SeriesChartType.Radar;
            seriesRadar.Color = Color.FromArgb(128, Color.Blue);//semi-transparent color
            chartRadar.Series.Add(seriesRadar);


            //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>> column
            chartColumn.ChartAreas.Clear();
            chartAreaColumn = new ChartArea("ViewArea");
            chartAreaColumn.Position = new ElementPosition(0, 0, 100, 100);
            chartAreaColumn.AxisY.Maximum = 100;
            chartColumn.ChartAreas.Add(chartAreaColumn);

            // Create Series
            seriesColumn = new Series("");
            seriesColumn.ChartType = SeriesChartType.Column;
            seriesColumn.Color = Color.FromArgb(128, Color.Blue);//semi-transparent color
            chartColumn.Series.Add(seriesColumn);


            /////////////////////////// 設定 Timer
            timer1Sec.Tick += new EventHandler(RefreshChart);
            timer1Sec.Interval = 1000;
            timer1Sec.Start();
        }
        //===============================================
        private void FormChart_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1Sec.Stop();
        }
        //===============================================
        private void RefreshChart(object sender, EventArgs e)
        {
            // line chart
            seriesLineAtt.Points.AddXY(iSec, CLS_DATA.fAtt);
            seriesLineMed.Points.AddXY(iSec, CLS_DATA.fMed);
            if (iSec > 10)
            {
                chartAreaLine.AxisX.ScaleView.Position = iSec - 10; //將視窗焦點維持在最新的點那邊
            }
            iSec++;

            // radar chart
            seriesRadar.Points.Clear();
            seriesRadar.Points.AddXY("δ", CLS_DATA.dDeltaPercent*100);
            seriesRadar.Points.AddXY("θ", CLS_DATA.dThetaPercent * 100);
            seriesRadar.Points.AddXY("low α", CLS_DATA.dLowAlphaPercent * 100);
            seriesRadar.Points.AddXY("high α", CLS_DATA.dHighAlphaPercent * 100);
            seriesRadar.Points.AddXY("low β", CLS_DATA.dLowBetaPercent * 100);
            seriesRadar.Points.AddXY("high β", CLS_DATA.dHighBetaPercent * 100);
            seriesRadar.Points.AddXY("low γ", CLS_DATA.dLowGammaPercent * 100);
            seriesRadar.Points.AddXY("high γ", CLS_DATA.dHighGammaPercent * 100);

            // column
            seriesColumn.Points.Clear();
            seriesColumn.Points.AddXY("δ", CLS_DATA.dDeltaPercent * 100);
            seriesColumn.Points.AddXY("θ", CLS_DATA.dThetaPercent * 100);
            seriesColumn.Points.AddXY("low α", CLS_DATA.dLowAlphaPercent * 100);
            seriesColumn.Points.AddXY("high α", CLS_DATA.dHighAlphaPercent * 100);
            seriesColumn.Points.AddXY("low β", CLS_DATA.dLowBetaPercent * 100);
            seriesColumn.Points.AddXY("high β", CLS_DATA.dHighBetaPercent * 100);
            seriesColumn.Points.AddXY("low γ", CLS_DATA.dLowGammaPercent * 100);
            seriesColumn.Points.AddXY("high γ", CLS_DATA.dHighGammaPercent * 100);
        }
        //===============================================
    }
}
