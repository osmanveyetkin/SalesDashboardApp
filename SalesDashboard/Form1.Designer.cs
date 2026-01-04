namespace SalesDashboard
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.lblYil = new System.Windows.Forms.Label();
            this.cmbYil = new System.Windows.Forms.ComboBox();
            this.lblCeyrek = new System.Windows.Forms.Label();
            this.cmbCeyrek = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblFilterInfo = new System.Windows.Forms.Label();
            this.panelCards = new System.Windows.Forms.Panel();
            this.cardSatis = new System.Windows.Forms.Panel();
            this.lblToplamSatisLabel = new System.Windows.Forms.Label();
            this.lblToplamSatis = new System.Windows.Forms.Label();
            this.cardKar = new System.Windows.Forms.Panel();
            this.lblToplamKarLabel = new System.Windows.Forms.Label();
            this.lblToplamKar = new System.Windows.Forms.Label();
            this.cardSiparis = new System.Windows.Forms.Panel();
            this.lblToplamSiparisLabel = new System.Windows.Forms.Label();
            this.lblToplamSiparis = new System.Windows.Forms.Label();
            this.cardUrun = new System.Windows.Forms.Panel();
            this.lblToplamUrunLabel = new System.Windows.Forms.Label();
            this.lblToplamUrun = new System.Windows.Forms.Label();
            this.panelCharts = new System.Windows.Forms.Panel();
            this.chartQuarterly = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCategory = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelBestQuarter = new System.Windows.Forms.Panel();
            this.lblBestQuarterTitle = new System.Windows.Forms.Label();
            this.lblBestQuarter = new System.Windows.Forms.Label();
            this.lblBestQuarterProfit = new System.Windows.Forms.Label();
            this.dgvTop5 = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelFilters.SuspendLayout();
            this.panelCards.SuspendLayout();
            this.cardSatis.SuspendLayout();
            this.cardKar.SuspendLayout();
            this.cardSiparis.SuspendLayout();
            this.cardUrun.SuspendLayout();
            this.panelCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartQuarterly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategory)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.panelBestQuarter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1400, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(394, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = " Apple Sales Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblSubtitle.Location = new System.Drawing.Point(32, 45);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(184, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "2024-2025 Satış Analizi";
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelFilters.Controls.Add(this.lblYil);
            this.panelFilters.Controls.Add(this.cmbYil);
            this.panelFilters.Controls.Add(this.lblCeyrek);
            this.panelFilters.Controls.Add(this.cmbCeyrek);
            this.panelFilters.Controls.Add(this.lblKategori);
            this.panelFilters.Controls.Add(this.cmbKategori);
            this.panelFilters.Controls.Add(this.btnReset);
            this.panelFilters.Controls.Add(this.lblFilterInfo);
            this.panelFilters.Location = new System.Drawing.Point(0, 70);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(1400, 55);
            this.panelFilters.TabIndex = 1;
            // 
            // lblYil
            // 
            this.lblYil.AutoSize = true;
            this.lblYil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblYil.ForeColor = System.Drawing.Color.White;
            this.lblYil.Location = new System.Drawing.Point(30, 17);
            this.lblYil.Name = "lblYil";
            this.lblYil.Size = new System.Drawing.Size(31, 23);
            this.lblYil.TabIndex = 0;
            this.lblYil.Text = "Yıl:";
            // 
            // cmbYil
            // 
            this.cmbYil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbYil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbYil.ForeColor = System.Drawing.Color.White;
            this.cmbYil.Location = new System.Drawing.Point(60, 13);
            this.cmbYil.Name = "cmbYil";
            this.cmbYil.Size = new System.Drawing.Size(100, 31);
            this.cmbYil.TabIndex = 1;
            // 
            // lblCeyrek
            // 
            this.lblCeyrek.AutoSize = true;
            this.lblCeyrek.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCeyrek.ForeColor = System.Drawing.Color.White;
            this.lblCeyrek.Location = new System.Drawing.Point(180, 17);
            this.lblCeyrek.Name = "lblCeyrek";
            this.lblCeyrek.Size = new System.Drawing.Size(65, 23);
            this.lblCeyrek.TabIndex = 2;
            this.lblCeyrek.Text = "Çeyrek:";
            // 
            // cmbCeyrek
            // 
            this.cmbCeyrek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbCeyrek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCeyrek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCeyrek.ForeColor = System.Drawing.Color.White;
            this.cmbCeyrek.Location = new System.Drawing.Point(250, 13);
            this.cmbCeyrek.Name = "cmbCeyrek";
            this.cmbCeyrek.Size = new System.Drawing.Size(150, 31);
            this.cmbCeyrek.TabIndex = 3;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKategori.ForeColor = System.Drawing.Color.White;
            this.lblKategori.Location = new System.Drawing.Point(420, 17);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(78, 23);
            this.lblKategori.TabIndex = 4;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbKategori.ForeColor = System.Drawing.Color.White;
            this.cmbKategori.Location = new System.Drawing.Point(500, 13);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(150, 31);
            this.cmbKategori.TabIndex = 5;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(59)))), ((int)(((byte)(48)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(680, 10);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 35);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Sıfırla";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblFilterInfo
            // 
            this.lblFilterInfo.AutoSize = true;
            this.lblFilterInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblFilterInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblFilterInfo.Location = new System.Drawing.Point(800, 17);
            this.lblFilterInfo.Name = "lblFilterInfo";
            this.lblFilterInfo.Size = new System.Drawing.Size(140, 23);
            this.lblFilterInfo.TabIndex = 7;
            this.lblFilterInfo.Text = "Filtre: Tüm Veriler";
            // 
            // panelCards
            // 
            this.panelCards.Controls.Add(this.cardSatis);
            this.panelCards.Controls.Add(this.cardKar);
            this.panelCards.Controls.Add(this.cardSiparis);
            this.panelCards.Controls.Add(this.cardUrun);
            this.panelCards.Location = new System.Drawing.Point(30, 140);
            this.panelCards.Name = "panelCards";
            this.panelCards.Size = new System.Drawing.Size(1340, 100);
            this.panelCards.TabIndex = 2;
            // 
            // cardSatis
            // 
            this.cardSatis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cardSatis.Controls.Add(this.lblToplamSatisLabel);
            this.cardSatis.Controls.Add(this.lblToplamSatis);
            this.cardSatis.Location = new System.Drawing.Point(0, 0);
            this.cardSatis.Name = "cardSatis";
            this.cardSatis.Size = new System.Drawing.Size(310, 90);
            this.cardSatis.TabIndex = 0;
            // 
            // lblToplamSatisLabel
            // 
            this.lblToplamSatisLabel.AutoSize = true;
            this.lblToplamSatisLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToplamSatisLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblToplamSatisLabel.Location = new System.Drawing.Point(20, 12);
            this.lblToplamSatisLabel.Name = "lblToplamSatisLabel";
            this.lblToplamSatisLabel.Size = new System.Drawing.Size(105, 23);
            this.lblToplamSatisLabel.TabIndex = 0;
            this.lblToplamSatisLabel.Text = "Toplam Satış";
            // 
            // lblToplamSatis
            // 
            this.lblToplamSatis.AutoSize = true;
            this.lblToplamSatis.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamSatis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.lblToplamSatis.Location = new System.Drawing.Point(20, 40);
            this.lblToplamSatis.Name = "lblToplamSatis";
            this.lblToplamSatis.Size = new System.Drawing.Size(64, 50);
            this.lblToplamSatis.TabIndex = 1;
            this.lblToplamSatis.Text = "$0";
            // 
            // cardKar
            // 
            this.cardKar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cardKar.Controls.Add(this.lblToplamKarLabel);
            this.cardKar.Controls.Add(this.lblToplamKar);
            this.cardKar.Location = new System.Drawing.Point(340, 0);
            this.cardKar.Name = "cardKar";
            this.cardKar.Size = new System.Drawing.Size(310, 90);
            this.cardKar.TabIndex = 1;
            // 
            // lblToplamKarLabel
            // 
            this.lblToplamKarLabel.AutoSize = true;
            this.lblToplamKarLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToplamKarLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblToplamKarLabel.Location = new System.Drawing.Point(20, 12);
            this.lblToplamKarLabel.Name = "lblToplamKarLabel";
            this.lblToplamKarLabel.Size = new System.Drawing.Size(95, 23);
            this.lblToplamKarLabel.TabIndex = 0;
            this.lblToplamKarLabel.Text = "Toplam Kar";
            // 
            // lblToplamKar
            // 
            this.lblToplamKar.AutoSize = true;
            this.lblToplamKar.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamKar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(199)))), ((int)(((byte)(89)))));
            this.lblToplamKar.Location = new System.Drawing.Point(20, 40);
            this.lblToplamKar.Name = "lblToplamKar";
            this.lblToplamKar.Size = new System.Drawing.Size(64, 50);
            this.lblToplamKar.TabIndex = 1;
            this.lblToplamKar.Text = "$0";
            // 
            // cardSiparis
            // 
            this.cardSiparis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cardSiparis.Controls.Add(this.lblToplamSiparisLabel);
            this.cardSiparis.Controls.Add(this.lblToplamSiparis);
            this.cardSiparis.Location = new System.Drawing.Point(680, 0);
            this.cardSiparis.Name = "cardSiparis";
            this.cardSiparis.Size = new System.Drawing.Size(310, 90);
            this.cardSiparis.TabIndex = 2;
            // 
            // lblToplamSiparisLabel
            // 
            this.lblToplamSiparisLabel.AutoSize = true;
            this.lblToplamSiparisLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToplamSiparisLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblToplamSiparisLabel.Location = new System.Drawing.Point(20, 12);
            this.lblToplamSiparisLabel.Name = "lblToplamSiparisLabel";
            this.lblToplamSiparisLabel.Size = new System.Drawing.Size(119, 23);
            this.lblToplamSiparisLabel.TabIndex = 0;
            this.lblToplamSiparisLabel.Text = "Toplam Sipariş";
            // 
            // lblToplamSiparis
            // 
            this.lblToplamSiparis.AutoSize = true;
            this.lblToplamSiparis.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamSiparis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(149)))), ((int)(((byte)(0)))));
            this.lblToplamSiparis.Location = new System.Drawing.Point(20, 40);
            this.lblToplamSiparis.Name = "lblToplamSiparis";
            this.lblToplamSiparis.Size = new System.Drawing.Size(43, 50);
            this.lblToplamSiparis.TabIndex = 1;
            this.lblToplamSiparis.Text = "0";
            // 
            // cardUrun
            // 
            this.cardUrun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cardUrun.Controls.Add(this.lblToplamUrunLabel);
            this.cardUrun.Controls.Add(this.lblToplamUrun);
            this.cardUrun.Location = new System.Drawing.Point(1020, 0);
            this.cardUrun.Name = "cardUrun";
            this.cardUrun.Size = new System.Drawing.Size(310, 90);
            this.cardUrun.TabIndex = 3;
            // 
            // lblToplamUrunLabel
            // 
            this.lblToplamUrunLabel.AutoSize = true;
            this.lblToplamUrunLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToplamUrunLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblToplamUrunLabel.Location = new System.Drawing.Point(20, 12);
            this.lblToplamUrunLabel.Name = "lblToplamUrunLabel";
            this.lblToplamUrunLabel.Size = new System.Drawing.Size(153, 23);
            this.lblToplamUrunLabel.TabIndex = 0;
            this.lblToplamUrunLabel.Text = "Satılan Ürün Adedi";
            // 
            // lblToplamUrun
            // 
            this.lblToplamUrun.AutoSize = true;
            this.lblToplamUrun.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblToplamUrun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(82)))), ((int)(((byte)(222)))));
            this.lblToplamUrun.Location = new System.Drawing.Point(20, 40);
            this.lblToplamUrun.Name = "lblToplamUrun";
            this.lblToplamUrun.Size = new System.Drawing.Size(43, 50);
            this.lblToplamUrun.TabIndex = 1;
            this.lblToplamUrun.Text = "0";
            // 
            // panelCharts
            // 
            this.panelCharts.Controls.Add(this.chartQuarterly);
            this.panelCharts.Controls.Add(this.chartCategory);
            this.panelCharts.Location = new System.Drawing.Point(30, 255);
            this.panelCharts.Name = "panelCharts";
            this.panelCharts.Size = new System.Drawing.Size(1340, 300);
            this.panelCharts.TabIndex = 3;
            // 
            // chartQuarterly
            // 
            this.chartQuarterly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.Color.White;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.Color.White;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            chartArea1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            chartArea1.Name = "ChartArea1";
            this.chartQuarterly.ChartAreas.Add(chartArea1);
            legend1.BackColor = System.Drawing.Color.Transparent;
            legend1.ForeColor = System.Drawing.Color.White;
            legend1.Name = "Legend1";
            this.chartQuarterly.Legends.Add(legend1);
            this.chartQuarterly.Location = new System.Drawing.Point(0, 0);
            this.chartQuarterly.Name = "chartQuarterly";
            this.chartQuarterly.Size = new System.Drawing.Size(850, 290);
            this.chartQuarterly.TabIndex = 0;
            // 
            // chartCategory
            // 
            this.chartCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            chartArea2.BackColor = System.Drawing.Color.Transparent;
            chartArea2.Name = "ChartArea2";
            this.chartCategory.ChartAreas.Add(chartArea2);
            this.chartCategory.Location = new System.Drawing.Point(870, 0);
            this.chartCategory.Name = "chartCategory";
            this.chartCategory.Size = new System.Drawing.Size(470, 290);
            this.chartCategory.TabIndex = 1;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.panelBestQuarter);
            this.panelBottom.Controls.Add(this.dgvTop5);
            this.panelBottom.Location = new System.Drawing.Point(30, 570);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1340, 310);
            this.panelBottom.TabIndex = 4;
            // 
            // panelBestQuarter
            // 
            this.panelBestQuarter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panelBestQuarter.Controls.Add(this.lblBestQuarterTitle);
            this.panelBestQuarter.Controls.Add(this.lblBestQuarter);
            this.panelBestQuarter.Controls.Add(this.lblBestQuarterProfit);
            this.panelBestQuarter.Location = new System.Drawing.Point(0, 0);
            this.panelBestQuarter.Name = "panelBestQuarter";
            this.panelBestQuarter.Size = new System.Drawing.Size(300, 300);
            this.panelBestQuarter.TabIndex = 0;
            // 
            // lblBestQuarterTitle
            // 
            this.lblBestQuarterTitle.AutoSize = true;
            this.lblBestQuarterTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBestQuarterTitle.ForeColor = System.Drawing.Color.White;
            this.lblBestQuarterTitle.Location = new System.Drawing.Point(20, 20);
            this.lblBestQuarterTitle.Name = "lblBestQuarterTitle";
            this.lblBestQuarterTitle.Size = new System.Drawing.Size(186, 32);
            this.lblBestQuarterTitle.TabIndex = 0;
            this.lblBestQuarterTitle.Text = "En Karlı Çeyrek";
            // 
            // lblBestQuarter
            // 
            this.lblBestQuarter.AutoSize = true;
            this.lblBestQuarter.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblBestQuarter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(204)))), ((int)(((byte)(0)))));
            this.lblBestQuarter.Location = new System.Drawing.Point(20, 70);
            this.lblBestQuarter.Name = "lblBestQuarter";
            this.lblBestQuarter.Size = new System.Drawing.Size(59, 81);
            this.lblBestQuarter.TabIndex = 1;
            this.lblBestQuarter.Text = "-";
            // 
            // lblBestQuarterProfit
            // 
            this.lblBestQuarterProfit.AutoSize = true;
            this.lblBestQuarterProfit.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblBestQuarterProfit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(199)))), ((int)(((byte)(89)))));
            this.lblBestQuarterProfit.Location = new System.Drawing.Point(20, 150);
            this.lblBestQuarterProfit.Name = "lblBestQuarterProfit";
            this.lblBestQuarterProfit.Size = new System.Drawing.Size(30, 41);
            this.lblBestQuarterProfit.TabIndex = 2;
            this.lblBestQuarterProfit.Text = "-";
            // 
            // dgvTop5
            // 
            this.dgvTop5.AllowUserToAddRows = false;
            this.dgvTop5.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTop5.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.dgvTop5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTop5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTop5.ColumnHeadersHeight = 29;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTop5.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTop5.EnableHeadersVisualStyles = false;
            this.dgvTop5.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.dgvTop5.Location = new System.Drawing.Point(320, 0);
            this.dgvTop5.Name = "dgvTop5";
            this.dgvTop5.ReadOnly = true;
            this.dgvTop5.RowHeadersVisible = false;
            this.dgvTop5.RowHeadersWidth = 51;
            this.dgvTop5.Size = new System.Drawing.Size(1020, 300);
            this.dgvTop5.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1400, 900);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelCards);
            this.Controls.Add(this.panelCharts);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Apple Sales Dashboard";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.panelCards.ResumeLayout(false);
            this.cardSatis.ResumeLayout(false);
            this.cardSatis.PerformLayout();
            this.cardKar.ResumeLayout(false);
            this.cardKar.PerformLayout();
            this.cardSiparis.ResumeLayout(false);
            this.cardSiparis.PerformLayout();
            this.cardUrun.ResumeLayout(false);
            this.cardUrun.PerformLayout();
            this.panelCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartQuarterly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCategory)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBestQuarter.ResumeLayout(false);
            this.panelBestQuarter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.ComboBox cmbYil;
        private System.Windows.Forms.Label lblCeyrek;
        private System.Windows.Forms.ComboBox cmbCeyrek;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblFilterInfo;

        private System.Windows.Forms.Panel panelCards;
        private System.Windows.Forms.Panel cardSatis;
        private System.Windows.Forms.Label lblToplamSatisLabel;
        private System.Windows.Forms.Label lblToplamSatis;
        private System.Windows.Forms.Panel cardKar;
        private System.Windows.Forms.Label lblToplamKarLabel;
        private System.Windows.Forms.Label lblToplamKar;
        private System.Windows.Forms.Panel cardSiparis;
        private System.Windows.Forms.Label lblToplamSiparisLabel;
        private System.Windows.Forms.Label lblToplamSiparis;
        private System.Windows.Forms.Panel cardUrun;
        private System.Windows.Forms.Label lblToplamUrunLabel;
        private System.Windows.Forms.Label lblToplamUrun;

        private System.Windows.Forms.Panel panelCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartQuarterly;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCategory;

        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelBestQuarter;
        private System.Windows.Forms.Label lblBestQuarterTitle;
        private System.Windows.Forms.Label lblBestQuarter;
        private System.Windows.Forms.Label lblBestQuarterProfit;
        private System.Windows.Forms.DataGridView dgvTop5;
    }
}
