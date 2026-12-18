using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ChartDirector;
using Visifire.Charts;

namespace FirstChart
{
    class CLS_POLAR_CHART
    {
        /*
        static double[] dataX = { 0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
        static double[] dataY = new double[100];// = { 0, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
        static double[] dataZ = new double[1100];
        static int iTotData = dataZ.Length;
        static int iDataCnt = 0;
        static int iYCnt = 0;
        */
        static List<double> listDataY = new List<double>();
        static List<double> listDataZ = new List<double>();



        //SurfaceChart surfaceChart;
        //=============================================================================
        public void init()
        {
            //surfaceChart = new SurfaceChart(500, 400, 0xffffff, 0x888888);
        }
        //=============================================================================
        //Name of demo module
        public string getName() { return "Surface Perspective"; }
        //=============================================================================
        //Number of charts produced in this demo module
        public int getNoOfCharts() { return 6; }
        //=============================================================================
        public void ClearData()
        {
            listDataY.Clear();
            listDataZ.Clear();
        }
        //=============================================================================
        /*
        public void AddData(CLS_RawData newRawData)
        {
            listDataY.Add(listDataY.Count);

            listDataZ.Add(0);
            listDataZ.Add((double)newRawData.fDelta);
            listDataZ.Add((double)newRawData.fTheta);
            listDataZ.Add((double)newRawData.fLowAlpha);
            listDataZ.Add((double)newRawData.fHighAlpha);
            listDataZ.Add((double)newRawData.fLowBeta);
            listDataZ.Add((double)newRawData.fHighBeta);
            listDataZ.Add((double)newRawData.fLowGamma);
            listDataZ.Add((double)newRawData.fHighGamma);
        }
        */
        //=============================================================================
        //Main code for creating charts
        public void createChart(WinChartViewer viewer, int aiElev, int aiRot, int iSmoothX, int iSmoothY)
        {
            //double[] dDataX= { 1.625, 5.125, 8.375, 10.875, 14.875, 23.875, 35.375, 45.375 };
            double[] dDataX = { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            double[] dDataY = listDataY.ToArray();
            double[] dDataZ = listDataZ.ToArray();
            // the perspective level
            //int perspective = chartIndex * 12;

            // Create a SurfaceChart object of size 360 x 360 pixels, with white (ffffff) background
            // and grey (888888) border.
            SurfaceChart surfaceChart = new SurfaceChart(700, 400);//, 0xffffff, 0x888888);
            surfaceChart.setWallVisibility(true, false, false);
            surfaceChart.setWallColor(0xffffff, -1, -1, -1);

            //c.layout();
            //c.setZAxisPos(100000);


            // Set the perspective level
            //c.setPerspective(perspective);//example is 8*12
            surfaceChart.setPerspective(96.0);
            //c.addTitle("Perspective = " + perspective);

            // Set the center of the plot region at (195, 165), and set width x depth x height to
            // 200 x 200 x 150 pixels
            surfaceChart.setPlotRegion(350, 150, 450, 300, 200);

            // Set the plot region wall thichness to 5 pixels
            surfaceChart.setWallThickness(1);

            // Set the elevation and rotation angles to 30 and 30 degrees
            surfaceChart.setViewAngle(aiElev, aiRot);  //(30,30)

            // Set the data to use to plot the chart
            surfaceChart.setData(dDataX, dDataY, dDataZ);

            // Spline interpolate data to a 40 x 40 grid for a smooth surface
            //平滑化補間，***如果動態增加資料，因為平滑化會導致圖形會亂跳，因為每秒都因為新的資料
            //  導致平滑後的結果不一樣
            surfaceChart.setInterpolation(iSmoothX, iSmoothY);

            // Use smooth gradient coloring.
            surfaceChart.colorAxis().setColorGradient();

            string[] stra = { "0", "delta", "theta", "low alpha", "high alpha", "low beta", "high beta", "low gamma", "high gamma" };
            //surfaceChart.setMonthNames(stra);
            surfaceChart.xAxis().setLabels(stra);
            // Output the chart
            viewer.Chart = surfaceChart;
        }
        //==========================================================================
        static int idx = 0;
        public void createChart(WinChartViewer viewer, int chartIndex)
        {
            // The data for the chart
            double[,] data = new double[5,5]{ 
                              {90, 60, 30, 75, 40 },
                              {80, 60, 40, 75, 40 },
                              {70, 60, 50, 75, 40 },
                              {60, 60, 60, 75, 40 },
                              {50, 60, 70, 75, 40 }
                              };
            double[] data1 = { 90, 60, 30, 75, 40 };
            double[] data2 = { 80, 60, 40, 75, 40 };
            double[] data3 = { 70, 60, 50, 75, 40 };
            double[] data4 = { 60, 60, 60, 75, 40 };
            double[] data5 = { 50, 60, 70, 75, 40 };

            // The labels for the chart
            string[] labels = { "Speed", "Reliability", "Comfort", "Safety", "Efficiency" };

            // Create a PolarChart object of size 450 x 350 pixels
            PolarChart c = new PolarChart(450, 350);

            // Set center of plot area at (225, 185) with radius 150 pixels
            c.setPlotArea(225, 185, 150);

            // Add an area layer to the polar chart
            switch (idx)
            {
                case 0: c.addAreaLayer(data1, 0x9999ff); break;
                case 1: c.addAreaLayer(data2, 0x9999ff); break;
                case 2: c.addAreaLayer(data3, 0x9999ff); break;
                case 3: c.addAreaLayer(data4, 0x9999ff); break;
                case 4: c.addAreaLayer(data5, 0x9999ff); break;
            }
            
            idx++;
            if (idx == 5)
                idx = 0;

            // Set the labels to the angular axis as spokes
            c.angularAxis().setLabels(labels);

            // Output the chart
            viewer.Chart = c;

            //include tool tip for the chart
            viewer.ImageMap = c.getHTMLImageMap("clickable", "", "title='{label}: score = {value}'");
        }
        //=============================================================================
        public void createPolarChart(WinChartViewer viewer, int chartIndex)
        {
            // The data for the chart
            double[] data0 = {15.1, 2.6, 1.5, 2.2, 5.1, 4.3, 4.0, 9.0, 1.7, 8.8, 9.9, 9.5, 9.4, 1.8,
                2.1, 2.3, 3.5, 7.7, 8.8, 6.1, 5.0, 3.1, 6.0, 4.3};
            double[] angles0 = {0, 15, 30, 45, 60, 75, 90, 105, 120, 135, 150, 165, 180, 195, 210,
                225, 240, 255, 270, 285, 300, 315, 330, 345};

            double[] data1 = {8.1, 2.5, 5, 5.2, 6.5, 8.5, 9, 7.6, 8.7, 6.4, 5.5, 5.4, 3.0, 8.7, 7.1,
                8.8, 7.9, 2.2, 5.0, 4.0, 1.5, 7.5, 8.3, 9.0};
            double[] angles1 = {0, 15, 30, 45, 60, 75, 90, 105, 120, 135, 150, 165, 180, 195, 210,
                225, 240, 255, 270, 285, 300, 315, 330, 345};

            double[] data2 = {20, 30, 20, 40, 10, 50, 5, 80};
            double[] angles2 = { 0, 45, 90, 135, 180, 225, 270, 325 };

            // Create a PolarChart object of size 460 x 460 pixels
            PolarChart c = new PolarChart(460, 460);


            // Add a title to the chart at the top left corner using 15pt Arial Bold Italic font
            //c.addTitle2(Chart.TopLeft, "<*underline=2*>EM Field Strength", "Arial Bold Italic", 15);

            // Set center of plot area at (230, 240) with radius 180 pixels
            c.setPlotArea(230, 240, 180);

            // Set the grid style to circular grid
            //c.setGridStyle(false);

            // Add a legend box at the top right corner of the chart using 9pt Arial Bold font
            //c.addLegend(459, 0, true, "Arial Bold", 9).setAlignment(Chart.TopRight);

            // Set angular axis as 0 - 360, with a spoke every 30 units
            string[] stra = { "a", "b", "c", "d", "e", "f", "g", "h" };
            c.radialAxis().setLinearScale(0, 20, 20);
            c.angularAxis().setLabels(stra);
            //string[] strl = {"a","b","c","d","e","f","g","h"};
            //c.angularAxis().setLinearScale2(0, 100, strl);


            for (int ii = 0; ii < 24; ii++)
            {
                data0[ii] = data0[ii] * (1 - idx * 0.02);
            }
            c.addSplineAreaLayer(data0, 0xff9999, "Above 100MHz").setAngles(angles0);

            idx++;
            if (idx == 10)
                idx = 0;

            /*
            // Add a red (0xff9999) spline area layer to the chart using (data0, angles0)
            switch (idx)
            {
                case 0: c.addSplineAreaLayer(data2, 0xff9999, "Above 100MHz").setAngles(angles2); break;
                case 1: c.addSplineAreaLayer(data0, 0xff9999, "Above 100MHz").setAngles(angles0); break;
            }

            */

            /*
            // Add a blue (0xff) spline line layer to the chart using (data1, angle1)
            PolarSplineLineLayer layer1 = c.addSplineLineLayer(data1, 0x0000ff, "Below 100MHz");
            layer1.setAngles(angles1);
            // Set the line width to 3 pixels
            layer1.setLineWidth(3);
            */

            // Output the chart
            viewer.Chart = c;

            //include tool tip for the chart
            //viewer.ImageMap = c.getHTMLImageMap("clickable", "",
            //    "title='{dataSetName} EM field at {angle} deg: {value} Watt'");
        }
        //============================
        public void DrawBrainwaveRadarChart(WinChartViewer viewer, double dw, double dh)
        {
            int iw = Convert.ToInt32(dw);
            int ih = Convert.ToInt32(dh);

            double[] data1 = { 100, 85, 100, 80, 70,10,20,30 };

            string[] labels = {"delta","theta", "low\nalpha","high\nalpha","low\nbeta","high\nbeta",
                                  "low\ngamma","high\ngamma"};

            // Create a PolarChart object of size 480 x 460 pixels. Set background color to silver,
            // with 1 pixel 3D border effect
            PolarChart c = new PolarChart(iw, ih, Chart.CColor(System.Drawing.Color.White), 0x000000, 1);

            c.addTitle("原始腦波雷達圖", "Times New Roman Bold", 15, 0xffffff).setBackground(0x0000ff);

            
            // Set plot area center at (240, 270), with 150 pixels radius
            c.setPlotArea(iw / 2, ih / 2, Convert.ToInt32(ih*0.3));
            

            // Use 1 pixel width semi-transparent black (c0000000) lines as grid lines
            c.setGridColor(unchecked((int)0x00000000), 1, unchecked((int)0x00000000), 1);

            // Set the labels to the angular axis as spokes.
            c.angularAxis().setLabels(labels);
            // Set radial axis from 0 - 100 with a tick every 20 units
            c.radialAxis().setLinearScale(0, 100, 20);
            // Just show the radial axis as a grid line. Hide the axis labels by setting the label
            // color to Transparent
            c.radialAxis().setColors(unchecked((int)0x00000000), Chart.Transparent);

            // Add a legend box at top-center of plot area (240, 35) using horizontal layout. Use
            // 10pt Arial Bold font, with silver background and 1 pixel 3D border effect.
            //LegendBox b = c.addLegend(240, 35, false, "Arial Bold", 10);
            //b.setAlignment(Chart.TopCenter);
            //b.setBackground(Chart.silverColor(), Chart.Transparent, 1);

            for(int ii=0; ii<8; ii++)
                data1[ii] = data1[ii] * (1 - idx * 0.04);

            c.addSplineAreaLayer(data1, 0xff9999, "aaa");

            idx++;
            if (idx == 10)
                idx = 0;

            viewer.Chart = c;
        }
        //-----------------------------------------------        
        public Visifire.Charts.Chart gDrawPiechartAtt()
        {
            Visifire.Charts.Chart chart = new Visifire.Charts.Chart();
            //chart.Width = 500;
            //chart.Height = 900;
            chart.AnimationEnabled = false;

            Title title = new Title();
            title.Text = "專注力分布";
            chart.Titles.Add(title);

            DataSeries dataSeries = new DataSeries();
            dataSeries.RenderAs = RenderAs.Pie;

            DataPoint dataPoint;
            string[] strArr = new string[4];
            strArr[0] = "0~40";
            strArr[1] = "41~60";
            strArr[2] = "61~80";
            strArr[3] = "81~100";
            for (int i = 0; i < 4; i++)
            {
                dataPoint = new DataPoint();
                dataPoint.YValue = 10 + i * 5;
                dataPoint.AxisXLabel = strArr[i];

                dataSeries.DataPoints.Add(dataPoint);
            }

            chart.Series.Add(dataSeries);
            //chart.Rendered += new EventHandler(chart_Rendered);
            //piechart1.Child = chart;
            return chart;
        }
        //============================
    }
}
