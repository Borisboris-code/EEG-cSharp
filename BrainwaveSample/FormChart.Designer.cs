
namespace FirstChart
{
    partial class FormChart
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.chartLine = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartRadar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartColumn = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRadar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartColumn)).BeginInit();
            this.SuspendLayout();
            // 
            // chartLine
            // 
            chartArea1.Name = "ChartArea1";
            this.chartLine.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartLine.Legends.Add(legend1);
            this.chartLine.Location = new System.Drawing.Point(12, 12);
            this.chartLine.Name = "chartLine";
            this.chartLine.Size = new System.Drawing.Size(1133, 320);
            this.chartLine.TabIndex = 0;
            this.chartLine.Text = "chart1";
            // 
            // chartRadar
            // 
            chartArea2.Name = "ChartArea1";
            this.chartRadar.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartRadar.Legends.Add(legend2);
            this.chartRadar.Location = new System.Drawing.Point(12, 347);
            this.chartRadar.Name = "chartRadar";
            this.chartRadar.Size = new System.Drawing.Size(359, 312);
            this.chartRadar.TabIndex = 1;
            this.chartRadar.Text = "chart2";
            // 
            // chartColumn
            // 
            chartArea3.Name = "ChartArea1";
            this.chartColumn.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartColumn.Legends.Add(legend3);
            this.chartColumn.Location = new System.Drawing.Point(441, 347);
            this.chartColumn.Name = "chartColumn";
            this.chartColumn.Size = new System.Drawing.Size(704, 312);
            this.chartColumn.TabIndex = 2;
            this.chartColumn.Text = "chart2";
            // 
            // FormChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 671);
            this.Controls.Add(this.chartColumn);
            this.Controls.Add(this.chartRadar);
            this.Controls.Add(this.chartLine);
            this.Name = "FormChart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormChart";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormChart_FormClosing);
            this.Load += new System.EventHandler(this.FormChart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartRadar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartColumn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartLine;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRadar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartColumn;
    }
}