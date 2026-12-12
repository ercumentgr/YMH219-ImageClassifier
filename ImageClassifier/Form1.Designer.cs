namespace ImageClassifier;

partial class Form1
{
    private readonly PictureBox goruntu = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, AccessibleName = "Seçilen görüntü" };
    private readonly Label tahmin = new() { AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold) };
    private readonly Label guven = new() { AutoSize = true };
    private readonly Label durum = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    private void InitializeComponent()
    {
        Text = "Şekil Sınıflandırıcı";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(780, 460);
        MinimumSize = new Size(660, 390);
        Font = new Font("Segoe UI", 11);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 240, 248);
        ForeColor = Color.FromArgb(37, 29, 64);

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(24) };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        var baslik = new Label { Text = "Şekil Sınıflandırıcı", AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold) };
        duzen.Controls.Add(baslik, 0, 0);
        duzen.SetColumnSpan(baslik, 2);
        duzen.Controls.Add(goruntu, 0, 1);

        var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, Dock = DockStyle.Fill, Padding = new Padding(20, 12, 0, 0) };
        panel.Controls.Add(new Label { Text = "Tahmin edilen kategori", AutoSize = true });
        panel.Controls.Add(tahmin);
        panel.Controls.Add(guven);
        duzen.Controls.Add(panel, 1, 1);
        duzen.Controls.Add(durum, 0, 2);
        duzen.SetColumnSpan(durum, 2);

        var sec = new Button { Text = "Görüntü seç", Size = new Size(151, 39), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(84, 55, 145), ForeColor = Color.White };
        sec.Click += (_, _) => GorselSec();
        duzen.Controls.Add(sec, 0, 3);
        Controls.Add(duzen);
    }
}
