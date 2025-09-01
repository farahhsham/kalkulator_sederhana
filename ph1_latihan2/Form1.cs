using System;
using System.Globalization;
using System.Windows.Forms;

namespace ph1_latihan2
{
    public partial class Form1 : Form
    {
        // state kalkulator
        private string input = "";
        private string operatorSimbol = "";
        private double nilai1 = 0;
        private bool operatorDipilih = false;

        public Form1()
        {
            InitializeComponent();
            // pastikan layar mulai dengan 0
            txtDisplay.Text = "0";
            lblOperasi.Text = "";
        }

        // semua tombol angka & dot diarahkan kesini
        private void Angka_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string teks = btn.Text;

            if (operatorDipilih)
            {
                // mulai input baru setelah memilih operator
                input = "";
                operatorDipilih = false;
            }

            // jika dot, pastikan tidak duplikat
            if (teks == ".")
            {
                var sep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
                if (string.IsNullOrEmpty(input))
                    input = "0" + sep;
                else if (!input.Contains(sep))
                    input += sep;
            }
            else
            {
                // angka
                if (input == "0")
                    input = teks; // ganti 0 pertama
                else
                    input += teks;
            }

            UpdateDisplay(input);
        }

        // operator (+ - x ÷ %)
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string op = btn.Text;

            // jika belum ada input, biarkan (anggap 0)
            double current = 0;
            double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out current);

            // jika sebelumnya sudah ada operator dan belum tekan sama dengan, hitung chaining
            if (!string.IsNullOrEmpty(operatorSimbol) && !operatorDipilih)
            {
                // lakukan operasi sebelumnya dulu
                nilai1 = Hitung(nilai1, current, operatorSimbol);
                UpdateDisplay(nilai1.ToString(CultureInfo.CurrentCulture));
            }
            else
            {
                nilai1 = current;
            }

            operatorSimbol = op;
            operatorDipilih = true;
            // label akan dirangkai ulang di UpdateDisplay berikutnya
            lblOperasi.Text = $"{nilai1} {operatorSimbol}";
        }

        // tombol sama dengan
        private void btnSamaDengan_Click(object sender, EventArgs e)
        {
            double current = 0;
            double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out current);

            try
            {
                double hasil = Hitung(nilai1, current, operatorSimbol);

                // tampilkan operasi lengkap di label (seperti kalkulator HP)
                if (!string.IsNullOrEmpty(operatorSimbol))
                    lblOperasi.Text = $"{nilai1} {operatorSimbol} {current}";
                else
                    lblOperasi.Text = input;

                // tampilkan hasil final di display
                txtDisplay.Text = hasil.ToString(CultureInfo.CurrentCulture);

                // reset state: hasil jadi input, operator reset
                input = hasil.ToString(CultureInfo.CurrentCulture);
                operatorSimbol = "";
                operatorDipilih = false;
            }
            catch (DivideByZeroException)
            {
                UpdateDisplay("Error");
                input = "";
                operatorSimbol = "";
                lblOperasi.Text = "";
            }
        }

        // C (clear all)
        private void btnClear_Click(object sender, EventArgs e)
        {
            input = "";
            operatorSimbol = "";
            nilai1 = 0;
            operatorDipilih = false;
            UpdateDisplay("0");
            lblOperasi.Text = "";
        }

        // CE (clear entry)
        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            input = "";
            UpdateDisplay("0");
        }

        // Backspace
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(input))
            {
                input = input.Substring(0, input.Length - 1);
                if (input == "")
                    UpdateDisplay("0");
                else
                    UpdateDisplay(input);
            }
            else
            {
                UpdateDisplay("0");
            }
        }

        // +/- ubah tanda
        private void btnPlusMinus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input))
                return;

            if (input.StartsWith("-"))
                input = input.Substring(1);
            else
                input = "-" + input;

            UpdateDisplay(input);
        }

        // Akar kuadrat
        private void btnAkar_Click(object sender, EventArgs e)
        {
            double val = 0;
            if (!double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out val))
                val = 0;

            if (val < 0)
            {
                UpdateDisplay("Error");
                input = "";
                return;
            }

            double hasil = Math.Sqrt(val);
            input = hasil.ToString(CultureInfo.CurrentCulture);
            UpdateDisplay(input);
        }

        // Persen (anggap sebagai nilai1 % current)
        private void btnPersen_Click(object sender, EventArgs e)
        {
            double current = 0;
            double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out current);

            // jika ada nilai1 dan operator, hitung persen dari nilai1
            if (!string.IsNullOrEmpty(operatorSimbol))
            {
                double persen = (nilai1 * current) / 100.0;
                input = persen.ToString(CultureInfo.CurrentCulture);
                UpdateDisplay(input);
            }
            else
            {
                // jika tidak ada operator, persen dari current (current/100)
                double persen = current / 100.0;
                input = persen.ToString(CultureInfo.CurrentCulture);
                UpdateDisplay(input);
            }
        }

        // helper: hitung a op b
        private double Hitung(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "x":
                case "×": return a * b;
                case "÷":
                case "/":
                    if (b == 0) throw new DivideByZeroException();
                    return a / b;
                case "%": return a % b;
                default: return b;
            }
        }

        // update textbox display (sekaligus preview hasil & rakit label operasi)
        private void UpdateDisplay(string teks)
        {
            // 1) Susun label operasi (atas)
            if (string.IsNullOrEmpty(operatorSimbol))
            {
                // belum ada operator → tampilkan input apa adanya
                lblOperasi.Text = string.IsNullOrEmpty(input) ? "0" : input;
            }
            else
            {
                // sudah ada operator → tampilkan "nilai1 op input"
                if (string.IsNullOrEmpty(input))
                    lblOperasi.Text = $"{nilai1} {operatorSimbol}";
                else
                    lblOperasi.Text = $"{nilai1} {operatorSimbol} {input}";
            }

            // 2) Tentukan yang ditampilkan di display (bawah)
            if (teks == "Error")
            {
                txtDisplay.Text = "Error";
                return;
            }

            // kalau ada operator & sedang mengisi operand ke-2 → preview hasil
            if (!string.IsNullOrEmpty(operatorSimbol) && double.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out double current))
            {
                try
                {
                    double preview = Hitung(nilai1, current, operatorSimbol);
                    txtDisplay.Text = preview.ToString(CultureInfo.CurrentCulture);
                }
                catch (DivideByZeroException)
                {
                    txtDisplay.Text = "Error";
                }
            }
            else
            {
                // selain itu tampilkan teks apa adanya
                txtDisplay.Text = teks;
            }
        }

        // shortcut: tombol dot jika diarahkan sebagai Angka_Click akan berfungsi
        // semua mapping event sudah di-setup di Designer (InitializeComponent)
    }
}
