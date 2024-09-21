using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LiveChartsCore.SkiaSharpView.WinForms;

namespace DesktopApplication
{
    public partial class StatisticsForm : Form
    {
        private PieChart pieChart;
        private CartesianChart barChart;

        public StatisticsForm()
        {
            InitializeComponent();

            // Initialize Pie Chart
            this.pieChart = new PieChart
            {
                Location = new System.Drawing.Point(50, 50), // Set location
                Size = new System.Drawing.Size(200, 300), // Set appropriate size
                Series = new ISeries[]
                {
                    new PieSeries<double> { Values = new double[] { 70 }, Name = "Employee" },
                    new PieSeries<double> { Values = new double[] { 30 }, Name = "Fired employee" },
                }
            };
            this.Controls.Add(this.pieChart);

            // Initialize Bar Chart
            this.barChart = new CartesianChart
            {
                Location = new System.Drawing.Point(400, 50), // Position it next to the pie chart
                Size = new System.Drawing.Size(400, 300), // Set appropriate size
                Series = new ISeries[]
                {
                    new ColumnSeries<int>
                    {
                        Values = new List<int> { 10, 50, 39, 50 }
                    }
                },
                XAxes = new List<Axis>
                {
                    new Axis { Labels = new List<string> { "January", "February", "March", "April" },
                    LabelsRotation = 45
                             }
                }
            };
            this.Controls.Add(this.barChart);
        }

        private void StatisticsForm_VisibleChanged(object sender, EventArgs e)
        {
            this.pieChart.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 70 }, Name = "Books" },
                new PieSeries<double> { Values = new double[] { 30 }, Name = "Audio books" },
            };

            this.barChart.Series = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = new List<int> { 10, 50, 39, 50 } 
                }
            };
        }
    }
}
