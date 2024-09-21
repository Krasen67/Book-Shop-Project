using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveChartsCore.SkiaSharpView.WinForms;

namespace DesktopApplication
{
    public partial class StatisticsForm : Form
    {
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart barChart;

        public StatisticsForm()
        {
            InitializeComponent();

            this.pieChart = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();  // Ensure this line exists
            this.Controls.Add(this.pieChart);
            this.pieChart.Location = new System.Drawing.Point(50, 50);  // Set appropriate location
            this.pieChart.Size = new System.Drawing.Size(400, 300);


            this.pieChart.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 70 }, Name = "Employee" },
                new PieSeries<double> { Values = new double[] { 30 }, Name = "Fired employee" },
            };

           
        }

        private void StatisticsForm_VisibleChanged(object sender, EventArgs e)
        {
            this.pieChart.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 70 }, Name = "Employee" },
                new PieSeries<double> { Values = new double[] { 30 }, Name = "Fired employee" },
            };
        }
    }
}
