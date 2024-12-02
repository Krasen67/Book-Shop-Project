using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LiveChartsCore.SkiaSharpView.WinForms;
using LogicLayer.Managers;
using DataAccessLayer;

namespace DesktopApplication
{
    public partial class StatisticsForm : Form
    {
        private OrderManager orderManager=new OrderManager(new OrderDBManager());
        private ProductManager ProductManager = new ProductManager(new ProductDBManager());
        private PieChart pieChart;
        private CartesianChart booksBarChart;
        private CartesianChart audiobooksBarChart;
        public StatisticsForm()
        {
            InitializeComponent();

            Label pieChartLabel = new Label
            {
                Text = "Overall Sales Distribution",
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(106, 320), // Centered above the Pie Chart
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(pieChartLabel);
            // Initialize Pie Chart
            this.pieChart = new PieChart
            {
                Location = new System.Drawing.Point(106, 340), // Adjusted Y-coordinate to move closer to the label
                Size = new System.Drawing.Size(180, 300), // Set appropriate size
                Series = new ISeries[]
                {
                    new PieSeries<double> { Values = new double[] { orderManager.GetTotalOrderedAudiobooks() }, Name = "Sold audiobooks" },
                    new PieSeries<double> { Values = new double[] { orderManager.GetTotalOrderedBooks() }, Name = "Sold books" },
                }
            };
            this.Controls.Add(this.pieChart);

            Label booksChartLabel = new Label
            {
                Text = "Top 5 Sold Books",
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(573, 320), // Centered above the Books Chart
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(booksChartLabel);

            // Initialize Bar Chart
            this.booksBarChart = new CartesianChart
            {
                Location = new System.Drawing.Point(573, 352), // Position it next to the pie chart
                Size = new System.Drawing.Size(400, 300), // Set appropriate size
            };
            this.Controls.Add(this.booksBarChart);

            Label audiobooksChartLabel = new Label
            {
                Text = "Top 5 Sold Audiobooks",
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(1060, 320), // Centered above the Audiobooks Chart
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(audiobooksChartLabel);

            this.audiobooksBarChart = new CartesianChart
            {
                Location = new System.Drawing.Point(1060, 352), // Position it below the books chart
                Size = new System.Drawing.Size(400, 300), // Set appropriate size
            };
            this.Controls.Add(this.audiobooksBarChart);
            LoadBarChartData();

        }

        private void StatisticsForm_VisibleChanged(object sender, EventArgs e)
        {
            this.pieChart.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { orderManager.GetTotalOrderedAudiobooks() }, Name = "Sold audiobooks" },
                new PieSeries<double> { Values = new double[] { orderManager.GetTotalOrderedBooks() }, Name = "Sold books" },
            };
            LoadBarChartData();
        }
        private void LoadBarChartData()
        {
            var bookChartData = ProductManager.GetBooksChartData();
            var audiobookChartData = ProductManager.GetAudiobooksChartData();

            // Prepare data for books bar chart
            this.booksBarChart.Series = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = bookChartData.Values
                }
                    };
                    this.booksBarChart.XAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = new List<string>(bookChartData.Keys),
                    LabelsRotation = 45
                }
            };

            // Prepare data for audiobooks bar chart
            this.audiobooksBarChart.Series = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = audiobookChartData.Values
                }
                    };
                    this.audiobooksBarChart.XAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = new List<string>(audiobookChartData.Keys),
                    LabelsRotation = 45
                }
            };
        }
    }
}

