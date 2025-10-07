using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace Tickect_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void maskedTextBox3_MaskInputRejected(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void SwapCities()
        {
            if (comboBox1.Text == comboBox2.Text && !string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Eyni şəhərə gedə bilməzsiniz. Zəhmət olmasa, fərqli şəhərlər seçin.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string temp = comboBox1.Text;
            comboBox1.Text = comboBox2.Text;
            comboBox2.Text = temp;
        }
        private void pictureBox1_Click(object sender, EventArgs e) => SwapCities();
        private void button2_Click(object sender, EventArgs e) => SwapCities();
        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Siyahıda silinəcək heç bir element yoxdur.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Siyahıdakı bütün məlumatları silməyə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listBox1.Items.Clear();
                MessageBox.Show("Siyahı təmizləndi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void button5_Click(object sender, EventArgs e) => this.Close();
        private void button4_Click(object sender, EventArgs e) => this.Close();
        private void button1_Click(object sender, EventArgs e)
        {
            var txtYer = textBox1; var txtAdSoyad = textBox2; var txtFIN = textBox3; var txtEmail = textBox4;
            MaskedTextBox mtxtDogumTarixi = maskedTextBox1; MaskedTextBox mtxtSaat = maskedTextBox2; MaskedTextBox mtxtTelefon = maskedTextBox3;
            if (string.IsNullOrWhiteSpace(comboBox1.Text) || string.IsNullOrWhiteSpace(comboBox2.Text) || string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtYer.Text) || string.IsNullOrWhiteSpace(mtxtDogumTarixi.Text) || string.IsNullOrWhiteSpace(mtxtSaat.Text) || string.IsNullOrWhiteSpace(txtFIN.Text) || string.IsNullOrWhiteSpace(mtxtTelefon.Text))
            {
                MessageBox.Show("Zəhmət olmasa, bütün sahələri doldurun.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string istenilenYer = txtYer.Text.Trim();
            if (!Regex.IsMatch(istenilenYer, "^[0-9]+$") || int.Parse(istenilenYer) > 200)
            {
                MessageBox.Show(Regex.IsMatch(istenilenYer, "^[0-9]+$") ? "Yer nömrəsi **200-dən böyük** ola bilməz." : "Yer nömrəsi yalnız **rəqəmlərdən** ibarət ola bilər.", "Yer Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!mtxtDogumTarixi.MaskCompleted || !mtxtSaat.MaskCompleted || !mtxtTelefon.MaskCompleted)
            {
                MessageBox.Show("Tarix, Saat və Telefon sahələrini maskaya uyğun **tam** daxil edin.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string email = txtEmail.Text.Trim();
            int atIndex = email.IndexOf('@');
            int dotIndex = email.LastIndexOf('.');
            if (atIndex <= 0 || dotIndex <= atIndex || dotIndex == email.Length - 1 || atIndex < 3)
            {
                MessageBox.Show("Email ünvanı yanlış formatdadır və ya istifadəçi adı hissəsi ən az 3 simvol olmalıdır.", "Email Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string fin = txtFIN.Text.Trim();
            if (fin.Length != 7 || !Regex.IsMatch(fin, "^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("FIN kodu mütləq **7 simvol** uzunluğunda olmalı və yalnız hərf/rəqəmdən ibarət olmalıdır.", "FIN Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Regex.IsMatch(fin, "[a-zA-Z]") || !Regex.IsMatch(fin, "[0-9]"))
            {
                MessageBox.Show("FIN kodu həm **hərf**, həm də **rəqəm** ehtiva etməlidir.", "FIN Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string tamAd = txtAdSoyad.Text.Trim();
            if (!tamAd.Contains(' '))
            {
                MessageBox.Show("Ad və soyad arasında **boşluq** olmalıdır.", "Ad/Soyad Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string[] adHisseleri = tamAd.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (adHisseleri.Length < 2) { MessageBox.Show("Ad və soyad daxil edilməlidir.", "Ad/Soyad Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            string ad = adHisseleri[0]; string soyad = adHisseleri[1];
            string letterPattern = "^[a-zA-ZğəüöçıİƏÜÖÇŞĞ]+$";
            if (!Regex.IsMatch(ad, letterPattern) || !Regex.IsMatch(soyad, letterPattern) || ad.Length < 3 || soyad.Length < 3)
            {
                MessageBox.Show("Ad və soyad yalnız **hərflərdən** ibarət olmalı və hər biri ən az **3 hərfdən** ibarət olmalıdır.", "Ad/Soyad Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (comboBox1.Text.Trim().Equals(comboBox2.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("'Haradan' və 'Haraya' şəhərləri eyni ola bilməz.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!DateTime.TryParse(mtxtDogumTarixi.Text, out DateTime dogumTarixi)) { MessageBox.Show("Doğum tarixi yanlış formatdadır.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            int yas = DateTime.Today.Year - dogumTarixi.Year;
            if (dogumTarixi.Date > DateTime.Today.AddYears(-yas)) yas--;
            const int MIN_YAS = 18; const int MAX_YAS = 100;
            if (yas < MIN_YAS || yas > MAX_YAS)
            {
                MessageBox.Show($"Yaşınız {yas}-dir. Bilet almaq üçün {MIN_YAS} ilə {MAX_YAS} arasında olmalıdır.", "Yaş Məhdudiyyəti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string cariMarsrut = $"{comboBox1.Text.Trim()}->{comboBox2.Text.Trim()}";
            foreach (string item in listBox1.Items)
            {
                if (item.Contains($"| YER: {istenilenYer}") && item.Contains($"MARŞRUT: {cariMarsrut}"))
                {
                    MessageBox.Show($"Seçdiyiniz '{istenilenYer}' nömrəli yer {cariMarsrut} marşrutu üçün artıq alınmışdır.", "Yer Alınmışdır", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            string biletMelumati = $@"
        AD/SOYAD: {ad} {soyad} | YAS: {yas}
        MARŞRUT: {cariMarsrut}
        TARİX/SAAT: {mtxtDogumTarixi.Text} / {mtxtSaat.Text} | YER: {istenilenYer}
        ƏLAQƏ: {mtxtTelefon.Text} / {email}
        FIN: {fin}
        ------------------------------------";
            listBox1.Items.Add(biletMelumati);
            MessageBox.Show("Bilet uğurla alındı!", "Uğur", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}