using System;
using System.Text;
using System.Windows.Forms;



namespace teplo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;

            listBox1.Items.Add("Круглое");
            listBox1.Items.Add("Квадратное");
            listBox1.Items.Add("Прямоугольное");
            listBox1.Items.Add("Длинная полоса");

            textBox1.Visible = false;
            label1.Visible = false;
            textBox2.Visible = false;
            label2.Visible = false;
        }

        private bool ValidateInput()
        {
            // 1. Проверка выбора формы окна
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите форму окна!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            string shape = listBox1.SelectedItem.ToString();

            // 2. Проверка основных геометрических параметров
            if (!double.TryParse(textBox1.Text, out double H) || H <= 0)
            {
                MessageBox.Show("Введите корректное значение длины/диаметра (положительное число)!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            double B = 0; 
            if (shape == "Прямоугольное" || shape == "Длинная полоса")
            {
                if (!double.TryParse(textBox2.Text, out B) || B <= 0)
                {
                    MessageBox.Show("Введите корректное значение ширины (положительное число)!",
                                   "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (B > H)
                {
                    MessageBox.Show("Ширина не может быть больше длины!",
                                   "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            // 3. Проверка толщины кладки (S)
            if (!double.TryParse(textBox5.Text, out double S) || S <= 0)
            {
                MessageBox.Show("Введите корректное значение толщины кладки (положительное число)!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 4. Проверка температур
            if (!double.TryParse(textBox3.Text, out double T_furnace) || T_furnace < 0)
            {
                MessageBox.Show("Введите корректную температуру печи (неотрицательное число)!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(textBox4.Text, out double T_env) || T_env < 0)
            {
                MessageBox.Show("Введите корректную температуру среды (неотрицательное число)!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (T_furnace <= T_env)
            {
                MessageBox.Show("Температура печи должна быть выше температуры среды!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 5. Проверка времени
            if (!double.TryParse(textBox12.Text, out double time) || time <= 0)
            {
                MessageBox.Show("Введите корректное значение времени (положительное число)!",
                               "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Все проверки пройдены
            return true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Скрываем все поля по умолчанию
            textBox1.Visible = false;
            label1.Visible = false;
            textBox2.Visible = false;
            label2.Visible = false;


            string selectedShape = listBox1.SelectedItem?.ToString();

            if (selectedShape == "Круглое")
            {
                label1.Text = "Диаметр (D, м):";
                //label2.Text = "Ширина (B, м):";
                label1.Visible = true;
                textBox1.Visible = true;
                //label2.Visible = true;
                //textBox2.Visible = true;
            }
            else if (selectedShape == "Прямоугольное")
            {
                label1.Text = "Длина (H, м):";
                label2.Text = "Ширина (B, м):";
                label1.Visible = true;
                textBox1.Visible = true;
                label2.Visible = true;
                textBox2.Visible = true;
            }
            else if (selectedShape == "Квадратное")
            {
                label1.Text = "Сторона (а, м):";
                //label2.Text = "Ширина (B, м):";
                label1.Visible = true;
                textBox1.Visible = true;
                //label2.Visible = true;
                //textBox2.Visible = true;
            }
            else if (selectedShape == "Длинная полоса")
            {
                label1.Text = "Длина (H, м):";
                label2.Text = "Ширина (B, м):";
                label1.Visible = true;
                textBox1.Visible = true;
                label2.Visible = true;
                textBox2.Visible = true;
            }

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return; // Если проверка не пройдена, расчет не выполняется

            try
            {
                string shape = listBox1.SelectedItem.ToString();
                double H = Convert.ToDouble(textBox1.Text);
                double B = shape == "Прямоугольное" ? Convert.ToDouble(textBox2.Text) : H;
                double S = shape != "Прямоугольное" ? Convert.ToDouble(textBox5.Text) : 0.25; // Пример для кладки

                double T_furnace = Convert.ToDouble(textBox3.Text);
                double T_env = Convert.ToDouble(textBox4.Text);
                double time = Convert.ToDouble(textBox12.Text);

                // Расчет площади
                double F = CalculateArea(shape, H, B);
                textBox6.Text = F.ToString("0.00");

                // Расчет отношений
                double BH = shape == "Прямоугольное" ? B / H : 0;
                double HS = H / S;
                textBox7.Text = BH.ToString("0.00");
                textBox8.Text = HS.ToString("0.00");

                // Расчет углового коэффициента
                double phi = CalculatePhi(shape, BH, HS, S, H);
                textBox9.Text = phi.ToString("0.00");

                // Расчет коэффициента диафрагмирования
                double Phi = phi / 2 - Math.Pow((1 - phi) / 6, 4);
                textBox10.Text = Phi.ToString("0.00");

                // Расчет тепловых потерь
                double Q = (5.67 * Phi * F * time * (Math.Pow((T_furnace / 100), 4) - Math.Pow((T_env / 100), 4))) / 1000;
                textBox11.Text = Q.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка расчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double CalculateArea(string shape, double dim1, double dim2)
        {
            return shape switch
            {
                "Круглое" => Math.PI * Math.Pow(dim1 / 2, 2),
                "Квадратное" => Math.Pow(dim1, 2),
                "Прямоугольное" or "Длинная полоса" => dim1 * dim2,
                _ => 0
            };
        }

        private double CalculatePhi(string shape, double BH, double HS, double delta, double H)
        {
            if (shape != "Прямоугольное")
            {
                return GetTableValue(shape, HS);
            }

            // Билинейная интерполяция для прямоугольных окон
            double lowerBH = Math.Floor(BH * 5) / 5;
            double upperBH = Math.Ceiling(BH * 5) / 5;
            double lowerHS = Math.Floor(HS);
            double upperHS = Math.Ceiling(HS);

            double phi1 = GetBasePhi(lowerBH, lowerHS, delta, H);
            double phi2 = GetBasePhi(upperBH, lowerHS, delta, H);
            double phi3 = GetBasePhi(lowerBH, upperHS, delta, H);
            double phi4 = GetBasePhi(upperBH, upperHS, delta, H);

            if (lowerHS == upperHS && lowerBH == upperBH) return phi1;
            if (lowerHS == upperHS) return phi1 + (phi2 - phi1) * (BH - lowerBH) / (upperBH - lowerBH);
            if (lowerBH == upperBH) return phi1 + (phi3 - phi1) * (HS - lowerHS) / (upperHS - lowerHS);

            double temp1 = phi1 + (phi2 - phi1) * (BH - lowerBH) / (upperBH - lowerBH);
            double temp2 = phi3 + (phi4 - phi3) * (BH - lowerBH) / (upperBH - lowerBH);
            return temp1 + (temp2 - temp1) * (HS - lowerHS) / (upperHS - lowerHS);
        }

        private double GetBasePhi(double BH, double HS, double delta, double H)
        {


            if (HS == 0.4)
            {
                return BH switch
                {
                    0.4 => 0.18,
                    1.0 => 0.01 * BH + 0.19 + 0.008 * (H / delta),
                    1.2 => 0.005 * BH + 0.21 + 0.008 * (H / delta),
                    1.4 => 0.018 * BH + 0.21 + 0.008 * (H / delta),
                    1.6 => 0.029 * BH + 0.21 + 0.008 * (H / delta),
                    1.8 => 0.031 * BH + 0.21 + 0.008 * (H / delta),
                    2.0 => 0.032 * BH + 0.21 + 0.008 * (H / delta),
                    2.5 => 0.034 * BH + 0.21 + 0.008 * (H / delta),
                    3.0 => 0.035 * BH + 0.21 + 0.008 * (H / delta),
                    4.0 => 0.034 * BH + 0.21 + 0.008 * (H / delta),
                    5.0 => 0.029 * BH + 0.21 + 0.008 * (H / delta),
                    10.0 => 0.018 * BH + 0.215 + 0.0078 * (H / delta),
                    _ => 0.32 * BH
                };
            }
            else if (HS == 1)
            {
                return BH switch
                {
                    0.4 => 0.18,
                    1.0 => 0.01 * BH + 0.19 + 0.008 * (H / delta),
                    1.2 => 0.005 * BH + 0.21 + 0.008 * (H / delta),
                    1.4 => 0.018 * BH + 0.21 + 0.008 * (H / delta),
                    1.6 => 0.029 * BH + 0.21 + 0.008 * (H / delta),
                    1.8 => 0.031 * BH + 0.21 + 0.008 * (H / delta),
                    2.0 => 0.032 * BH + 0.21 + 0.008 * (H / delta),
                    2.5 => 0.034 * BH + 0.21 + 0.008 * (H / delta),
                    3.0 => 0.035 * BH + 0.21 + 0.008 * (H / delta),
                    4.0 => 0.034 * BH + 0.21 + 0.008 * (H / delta),
                    5.0 => 0.029 * BH + 0.21 + 0.008 * (H / delta),
                    10.0 => 0.018 * BH + 0.215 + 0.0078 * (H / delta),
                    _ => 0.4 * BH
                };
            }
            else if (HS == 2)
            {
                return BH switch
                {
                    0.4 => 0.38,
                    0.8 => 0.4, // Добавлено для точности
                    1.0 => 0.1 * BH - 0.255 + 0.507 * Math.Log(HS + 1) + 0.02,
                    1.2 => 0.1 * BH - 0.255 + 0.507 * Math.Log(HS + 1) + 0.02,
                    1.4 => 0.125 * BH + 0.165 + 0.1 * Math.Log(HS + 1) + 0.021,
                    1.6 => 0.051 * BH - 0.345 + 0.507 * Math.Log(HS + 1) + 0.02,
                    1.8 => 0.1 * BH + 0.54 * Math.Log(HS + 1) - 0.27,
                    2.0 => 0.075 * BH + 0.57 * Math.Log(HS + 1) - 0.265,
                    2.5 => 0.04 * BH + 0.57 * Math.Log(HS + 1) - 0.195,
                    3.0 => 0.03 * BH + 0.54 * Math.Log(HS + 1) - 0.142,
                    4.0 => 0.02 * BH + 0.52 * Math.Log(HS + 1) - 0.09,
                    5.0 => 0.01 * BH + 0.52 * Math.Log(HS + 1) - 0.05,
                    10.0 => 0.006 * BH + 0.52 * Math.Log(HS + 1) - 0.03,
                    _ => 0.63 * BH
                };
            }
            else if (HS == 3)
            {
                return BH switch
                {
                    0.4 => 0.52,
                    1.0 => 0.19 * BH + 0.16 * Math.Log(HS + 1) + 0.14,
                    1.2 => 0.04 * BH + 0.28 * Math.Log(HS + 1) + 0.136,
                    1.4 => 0.095 * BH + 0.324 * Math.Log(HS + 1) + 0.01,
                    1.6 => 0.109 * BH + 0.317 * Math.Log(HS + 1) + 0.01,
                    1.8 => 0.102 * BH + 0.317 * Math.Log(HS + 1) + 0.02,
                    2.0 => 0.05 * BH + 0.389 * Math.Log(HS + 1) + 0.005,
                    2.5 => 0.027 * BH + 0.414 * Math.Log(HS + 1) + 0.01,
                    3.0 => 0.023 * BH + 0.421 * Math.Log(HS + 1) + 0.02,
                    4.0 => 0.02 * BH + 0.427 * Math.Log(HS + 1) + 0.01,
                    5.0 => 0.0028 * BH + 0.475 * Math.Log(HS + 1) + 0.01,
                    10.0 => 0.005 * BH + 0.471 * Math.Log(HS + 1) + 0.01,
                    _ => 0.7 * BH
                };
            }
            else if (HS == 4)
            {
                return BH switch
                {
                    0.4 => 0.61,
                    1.0 => 0.092 * BH + 0.339 * Math.Log(HS + 1) + 0.007,
                    1.2 => 0.071 * BH + 0.349 * Math.Log(HS + 1) + 0.007,
                    1.4 => 0.074 * BH + 0.35 * Math.Log(HS + 1) + 0.007,
                    1.6 => 0.071 * BH + 0.35 * Math.Log(HS + 1) + 0.007,
                    1.8 => 0.062 * BH + 0.3596 * Math.Log(HS + 1) + 0.007,
                    2.0 => 0.0687 * BH + 0.3562 * Math.Log(HS + 1) + 0.007,
                    2.5 => 0.018 * BH + 0.416 * Math.Log(HS + 1) + 0.007,
                    3.0 => 0.021 * BH + 0.416 * Math.Log(HS + 1) + 0.008,
                    4.0 => 0.019 * BH + 0.411 * Math.Log(HS + 1) + 0.007,
                    5.0 => 0.019 * BH + 0.475 * Math.Log(HS + 1) + 0.007,
                    10.0 => 0.008 * BH + 0.435 * Math.Log(HS + 1) + 0.001,
                    _ => 0.75 * BH
                };
            }
            else if (HS == 5)
            {
                return BH switch
                {
                    0.4 => 0.66,
                    1.0 => 0.1 * BH + 0.328 * Math.Log(HS + 1) + 0.006,
                    1.2 => 0.1 * BH + 0.328 * Math.Log(HS + 1) + 0.006,
                    1.4 => 0.1 * BH + 0.328 * Math.Log(HS + 1) + 0.006,
                    1.6 => 0.03 * BH + 0.386 * Math.Log(HS + 1) + 0.006,
                    1.8 => 0.05 * BH + 0.362 * Math.Log(HS + 1) + 0.006,
                    2.0 => 0.06 * BH + 0.355 * Math.Log(HS + 1) + 0.006,
                    2.5 => 0.02 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    3.0 => 0.02 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    4.0 => 0.01 * BH + 0.412 * Math.Log(HS + 1) + 0.006,
                    5.0 => 0.01 * BH + 0.417 * Math.Log(HS + 1) + 0.006,
                    10.0 => 0.01 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    _ => 0.77 * BH
                };
            }
            else if (HS > 5)
            {
                return BH switch
                {
                    0.4 => 0.69,
                    1.0 => 0.1 * BH + 0.329 * Math.Log(HS + 1) + 0.006,
                    1.2 => 0.1 * BH + 0.329 * Math.Log(HS + 1) + 0.006,
                    1.4 => 0.1 * BH + 0.329 * Math.Log(HS + 1) + 0.006,
                    1.6 => 0.03 * BH + 0.387 * Math.Log(HS + 1) + 0.006,
                    1.8 => 0.05 * BH + 0.362 * Math.Log(HS + 1) + 0.006,
                    2.0 => 0.06 * BH + 0.355 * Math.Log(HS + 1) + 0.006,
                    2.5 => 0.02 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    3.0 => 0.02 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    4.0 => 0.01 * BH + 0.412 * Math.Log(HS + 1) + 0.006,
                    5.0 => 0.01 * BH + 0.417 * Math.Log(HS + 1) + 0.006,
                    10.0 => 0.01 * BH + 0.401 * Math.Log(HS + 1) + 0.006,
                    _ => 0.8 * BH
                };
            }
            else if (HS < 0.4)
            {
                return 0.125 * HS * BH;
            }

            
            return 0;
        }

        private double GetTableValue(string shape, double HS)
        {
            double[] tableHS = { 0.4, 1, 2, 3, 4, 5, 6 };
            double[] tableValues = shape switch
            {
                "Длинная полоса" => new[] { 0.18, 0.41, 0.64, 0.73, 0.78, 0.84, 0.87 },
                "Квадратное" => new[] { 0.05, 0.19, 0.42, 0.55, 0.63, 0.69, 0.74 },
                "Круглое" => new[] { 0.03, 0.16, 0.38, 0.52, 0.61, 0.67, 0.72 },
                _ => new double[7]
            };

            // Линейная интерполяция
            for (int i = 0; i < tableHS.Length - 1; i++)
            {
                if (HS >= tableHS[i] && HS <= tableHS[i + 1])
                {
                    return tableValues[i] + (tableValues[i + 1] - tableValues[i])
                           * (HS - tableHS[i]) / (tableHS[i + 1] - tableHS[i]);
                }
            }

            return HS < tableHS[0] ? tableValues[0] : tableValues[^1];
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void ExportToExcelButton_Click_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV Files|*.csv",
                    FileName = "теплопотери_расчет.csv",
                    Title = "Сохранить результаты расчета"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var data = new List<(string Header, string Value)>
            {
                ("Форма окна", listBox1.SelectedItem?.ToString() ?? ""),
                ("Высота (H), м", textBox1.Text),
                ("Ширина (B), м", textBox2.Text),
                ("Толщина кладки (S), м", textBox5.Text),
                ("Температура печи, К", textBox3.Text),
                ("Температура среды, К", textBox4.Text),
                ("Время открытия, с", textBox12.Text),
                ("Площадь окна (F), м²", textBox6.Text),
                ("Отношение B:H", textBox7.Text),
                ("Отношение H:S", textBox8.Text),
                ("Угловой коэффициент (φ)", textBox9.Text),
                ("Коэффициент диафрагмирования (Φ)", textBox10.Text),
                ("Тепловые потери (Q), кДж", textBox11.Text)
            };

                    string EscapeCsv(string s)
                    {
                        if (string.IsNullOrEmpty(s))
                            return "";
                        if (s.Contains("\""))
                            s = s.Replace("\"", "\"\"");
                        if (s.Contains(",") || s.Contains(";") || s.Contains("\n") || s.Contains("\r"))
                            s = $"\"{s}\"";
                        return s;
                    }

                    var lines = new List<string>();

                    foreach (var item in data)
                    {
                        lines.Add($"{EscapeCsv(item.Header)},{EscapeCsv(item.Value)}");
                    }

                    File.WriteAllLines(saveFileDialog.FileName, lines, new UTF8Encoding(true));

                    MessageBox.Show("Результаты успешно экспортированы в файл!\n" +
                                    $"Файл сохранен: {saveFileDialog.FileName}",
                                    "Экспорт завершен",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel:\n{ex.Message}",
                                "Ошибка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

        }


    }
}
