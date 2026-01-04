using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SalesDashboard
{
    public partial class Form1 : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["AppleSalesDB"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFilters();
            LoadDashboard();
        }

        // Filtreleri doldur
        private void LoadFilters()
        {
            // Yıl ComboBox
            cmbYil.Items.Add("Tümü");
            cmbYil.Items.Add("2024");
            cmbYil.Items.Add("2025");
            cmbYil.SelectedIndex = 0;

            // Çeyrek ComboBox
            cmbCeyrek.Items.Add("Tümü");
            cmbCeyrek.Items.Add("Q1 (Ocak-Mart)");
            cmbCeyrek.Items.Add("Q2 (Nisan-Haziran)");
            cmbCeyrek.Items.Add("Q3 (Temmuz-Eylül)");
            cmbCeyrek.Items.Add("Q4 (Ekim-Aralık)");
            cmbCeyrek.SelectedIndex = 0;

            // Kategori ComboBox
            cmbKategori.Items.Add("Tümü");
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT KategoriAd FROM Kategoriler ORDER BY KategoriAd", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbKategori.Items.Add(reader["KategoriAd"].ToString());
                }
            }
            cmbKategori.SelectedIndex = 0;

            // Event handler'ları bağla
            cmbYil.SelectedIndexChanged += Filter_Changed;
            cmbCeyrek.SelectedIndexChanged += Filter_Changed;
            cmbKategori.SelectedIndexChanged += Filter_Changed;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        // Filtre SQL parçası oluştur
        private string GetFilterCondition()
        {
            string condition = " WHERE 1=1";

            // Yıl filtresi
            if (cmbYil.SelectedIndex > 0)
            {
                condition += $" AND YEAR(S.SatisTarihi) = {cmbYil.SelectedItem}";
            }

            // Çeyrek filtresi
            if (cmbCeyrek.SelectedIndex > 0)
            {
                condition += $" AND DATEPART(QUARTER, S.SatisTarihi) = {cmbCeyrek.SelectedIndex}";
            }

            // Kategori filtresi
            if (cmbKategori.SelectedIndex > 0)
            {
                condition += $" AND K.KategoriAd = N'{cmbKategori.SelectedItem}'";
            }

            return condition;
        }

        private void LoadDashboard()
        {
            LoadSummaryCards();
            LoadQuarterlyChart();
            LoadCategoryChart();
            LoadTop5Products();
            LoadBestQuarter();
            UpdateFilterInfo();
        }

        // Filtre bilgisini güncelle
        private void UpdateFilterInfo()
        {
            string info = "Filtre: ";
            info += cmbYil.SelectedIndex > 0 ? cmbYil.SelectedItem.ToString() : "Tüm Yıllar";
            info += " | ";
            info += cmbCeyrek.SelectedIndex > 0 ? $"Q{cmbCeyrek.SelectedIndex}" : "Tüm Çeyrekler";
            info += " | ";
            info += cmbKategori.SelectedIndex > 0 ? cmbKategori.SelectedItem.ToString() : "Tüm Kategoriler";
            lblFilterInfo.Text = info;
        }

        // Özet kartları doldur
        private void LoadSummaryCards()
        {
            string filter = GetFilterCondition();
            string joinClause = " FROM Satislar S JOIN Urunler U ON S.UrunID = U.UrunID JOIN Kategoriler K ON U.KategoriID = K.KategoriID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Toplam Satış
                SqlCommand cmd = new SqlCommand($"SELECT ISNULL(SUM(S.Adet * S.BirimFiyat), 0) {joinClause} {filter}", conn);
                object result = cmd.ExecuteScalar();
                lblToplamSatis.Text = string.Format("${0:N0}", result);

                // Toplam Kar
                cmd.CommandText = $"SELECT ISNULL(SUM(S.Adet * (S.BirimFiyat - S.Maliyet)), 0) {joinClause} {filter}";
                result = cmd.ExecuteScalar();
                lblToplamKar.Text = string.Format("${0:N0}", result);

                // Toplam Sipariş
                cmd.CommandText = $"SELECT COUNT(*) {joinClause} {filter}";
                result = cmd.ExecuteScalar();
                lblToplamSiparis.Text = result.ToString();

                // Toplam Ürün Satışı
                cmd.CommandText = $"SELECT ISNULL(SUM(S.Adet), 0) {joinClause} {filter}";
                result = cmd.ExecuteScalar();
                lblToplamUrun.Text = result.ToString();
            }
        }

        // Çeyreklik satış/kar grafiği
        private void LoadQuarterlyChart()
        {
            chartQuarterly.Series.Clear();
            chartQuarterly.ChartAreas[0].BackColor = Color.FromArgb(40, 40, 40);

            Series salesSeries = new Series("Satış");
            salesSeries.ChartType = SeriesChartType.Column;
            salesSeries.Color = Color.FromArgb(0, 122, 255);

            Series profitSeries = new Series("Kar");
            profitSeries.ChartType = SeriesChartType.Column;
            profitSeries.Color = Color.FromArgb(52, 199, 89);

            string filter = GetFilterCondition();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"SELECT 
                    CONCAT(YEAR(S.SatisTarihi), ' Q', DATEPART(QUARTER, S.SatisTarihi)) AS Ceyrek,
                    SUM(S.Adet * S.BirimFiyat) AS Satis,
                    SUM(S.Adet * (S.BirimFiyat - S.Maliyet)) AS Kar
                FROM Satislar S 
                JOIN Urunler U ON S.UrunID = U.UrunID 
                JOIN Kategoriler K ON U.KategoriID = K.KategoriID
                {filter}
                GROUP BY YEAR(S.SatisTarihi), DATEPART(QUARTER, S.SatisTarihi)
                ORDER BY YEAR(S.SatisTarihi), DATEPART(QUARTER, S.SatisTarihi)";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    salesSeries.Points.AddXY(reader["Ceyrek"].ToString(), Convert.ToDouble(reader["Satis"]));
                    profitSeries.Points.AddXY(reader["Ceyrek"].ToString(), Convert.ToDouble(reader["Kar"]));
                }
            }

            chartQuarterly.Series.Add(salesSeries);
            chartQuarterly.Series.Add(profitSeries);
        }

        // Kategori bazlı pasta grafiği
        private void LoadCategoryChart()
        {
            chartCategory.Series.Clear();

            Series series = new Series("Kategoriler");
            series.ChartType = SeriesChartType.Doughnut;

            Color[] colors = {
                Color.FromArgb(255, 59, 48),
                Color.FromArgb(255, 149, 0),
                Color.FromArgb(255, 204, 0),
                Color.FromArgb(52, 199, 89),
                Color.FromArgb(0, 122, 255),
                Color.FromArgb(88, 86, 214),
                Color.FromArgb(175, 82, 222)
            };

            string filter = GetFilterCondition();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"SELECT K.KategoriAd, SUM(S.Adet * S.BirimFiyat) AS Toplam
                FROM Satislar S
                JOIN Urunler U ON S.UrunID = U.UrunID
                JOIN Kategoriler K ON U.KategoriID = K.KategoriID
                {filter}
                GROUP BY K.KategoriAd
                ORDER BY Toplam DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                int i = 0;
                while (reader.Read())
                {
                    int idx = series.Points.AddXY(reader["KategoriAd"].ToString(), Convert.ToDouble(reader["Toplam"]));
                    series.Points[idx].Color = colors[i % colors.Length];
                    series.Points[idx].Label = reader["KategoriAd"].ToString();
                    i++;
                }
            }

            chartCategory.Series.Add(series);
        }

        // Top 5 ürün listesi
        private void LoadTop5Products()
        {
            string filter = GetFilterCondition();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"SELECT TOP 5 
                    U.UrunAd AS [Ürün],
                    K.KategoriAd AS [Kategori],
                    SUM(S.Adet) AS [Adet],
                    SUM(S.Adet * S.BirimFiyat) AS [Toplam Satış],
                    SUM(S.Adet * (S.BirimFiyat - S.Maliyet)) AS [Kar]
                FROM Satislar S
                JOIN Urunler U ON S.UrunID = U.UrunID
                JOIN Kategoriler K ON U.KategoriID = K.KategoriID
                {filter}
                GROUP BY U.UrunAd, K.KategoriAd
                ORDER BY [Toplam Satış] DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTop5.DataSource = dt;

                // Formatlama
                if (dgvTop5.Columns.Contains("Toplam Satış"))
                    dgvTop5.Columns["Toplam Satış"].DefaultCellStyle.Format = "C0";
                if (dgvTop5.Columns.Contains("Kar"))
                    dgvTop5.Columns["Kar"].DefaultCellStyle.Format = "C0";
            }
        }

        // En iyi çeyrek bilgisi
        private void LoadBestQuarter()
        {
            string filter = GetFilterCondition();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = $@"SELECT TOP 1 
                    CONCAT(YEAR(S.SatisTarihi), ' Q', DATEPART(QUARTER, S.SatisTarihi)) AS Ceyrek,
                    SUM(S.Adet * (S.BirimFiyat - S.Maliyet)) AS Kar
                FROM Satislar S
                JOIN Urunler U ON S.UrunID = U.UrunID
                JOIN Kategoriler K ON U.KategoriID = K.KategoriID
                {filter}
                GROUP BY YEAR(S.SatisTarihi), DATEPART(QUARTER, S.SatisTarihi)
                ORDER BY Kar DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblBestQuarter.Text = reader["Ceyrek"].ToString();
                    lblBestQuarterProfit.Text = string.Format("${0:N0}", reader["Kar"]);
                }
                else
                {
                    lblBestQuarter.Text = "-";
                    lblBestQuarterProfit.Text = "$0";
                }
            }
        }

        // Filtre sıfırlama
        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbYil.SelectedIndex = 0;
            cmbCeyrek.SelectedIndex = 0;
            cmbKategori.SelectedIndex = 0;
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
