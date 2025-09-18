namespace teplo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            textBox12 = new TextBox();
            label12 = new Label();
            textBox5 = new TextBox();
            label5 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            listBox1 = new ListBox();
            label = new Label();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            textBox11 = new TextBox();
            label11 = new Label();
            textBox10 = new TextBox();
            label10 = new Label();
            textBox9 = new TextBox();
            label9 = new Label();
            textBox8 = new TextBox();
            label8 = new Label();
            textBox7 = new TextBox();
            label7 = new Label();
            textBox6 = new TextBox();
            label6 = new Label();
            CalculateButton = new Button();
            ExportToExcelButton_Click = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox12);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(listBox1);
            groupBox1.Controls.Add(label);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(676, 325);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Исходные данные";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // textBox12
            // 
            textBox12.Location = new Point(273, 229);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(125, 27);
            textBox12.TabIndex = 15;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(25, 232);
            label12.Name = "label12";
            label12.Size = new Size(193, 20);
            label12.TabIndex = 14;
            label12.Text = "Время открытия окна (t, с)";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(273, 275);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 278);
            label5.Name = "label5";
            label5.Size = new Size(163, 20);
            label5.TabIndex = 12;
            label5.Text = "Толщина кладки (S, м)";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(273, 181);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 184);
            label4.Name = "label4";
            label4.Size = new Size(242, 20);
            label4.TabIndex = 10;
            label4.Text = "Температура окр. среды (Токр, К)";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(273, 135);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 138);
            label3.Name = "label3";
            label3.Size = new Size(201, 20);
            label3.TabIndex = 8;
            label3.Text = "Температура печи (Tпеч, К)";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(493, 87);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(342, 90);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 6;
            label2.Text = "Ширина окна (B, м)";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(164, 83);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 90);
            label1.Name = "label1";
            label1.Size = new Size(133, 20);
            label1.TabIndex = 4;
            label1.Text = "Длина окна (H, м)";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(206, 40);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(150, 24);
            listBox1.TabIndex = 3;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(25, 40);
            label.Name = "label";
            label.Size = new Size(165, 20);
            label.TabIndex = 2;
            label.Text = "Выберите форму окна";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(459, 265);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(8, 8);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBox11);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(textBox10);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(textBox9);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(textBox8);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(textBox7);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(textBox6);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(12, 384);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(676, 328);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Полученные данные";
            // 
            // textBox11
            // 
            textBox11.Location = new Point(302, 280);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(125, 27);
            textBox11.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(25, 283);
            label11.Name = "label11";
            label11.Size = new Size(273, 20);
            label11.TabIndex = 10;
            label11.Text = "Количество тепловых потерь (Q, кДж)";
            label11.Click += label11_Click;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(302, 228);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(125, 27);
            textBox10.TabIndex = 9;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(25, 231);
            label10.Name = "label10";
            label10.Size = new Size(271, 20);
            label10.TabIndex = 8;
            label10.Text = "Коэффициент диафрагмирования (Ф)";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(219, 178);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(125, 27);
            textBox9.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(25, 181);
            label9.Name = "label9";
            label9.Size = new Size(188, 20);
            label9.TabIndex = 6;
            label9.Text = "Угловой коэффициент (𝜑)";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(180, 130);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(125, 27);
            textBox8.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(25, 133);
            label8.Name = "label8";
            label8.Size = new Size(116, 20);
            label8.TabIndex = 4;
            label8.Text = "Отношение H:S";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(180, 85);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(125, 27);
            textBox7.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(25, 88);
            label7.Name = "label7";
            label7.Size = new Size(117, 20);
            label7.TabIndex = 2;
            label7.Text = "Отношение B:H";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(180, 42);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 45);
            label6.Name = "label6";
            label6.Size = new Size(149, 20);
            label6.TabIndex = 0;
            label6.Text = "Площадь окна (F, м)";
            // 
            // CalculateButton
            // 
            CalculateButton.Location = new Point(275, 347);
            CalculateButton.Name = "CalculateButton";
            CalculateButton.Size = new Size(135, 35);
            CalculateButton.TabIndex = 5;
            CalculateButton.Text = "Рассчитать";
            CalculateButton.UseVisualStyleBackColor = true;
            CalculateButton.Click += CalculateButton_Click;
            // 
            // ExportToExcelButton_Click
            // 
            ExportToExcelButton_Click.Location = new Point(460, 718);
            ExportToExcelButton_Click.Name = "ExportToExcelButton_Click";
            ExportToExcelButton_Click.Size = new Size(228, 29);
            ExportToExcelButton_Click.TabIndex = 6;
            ExportToExcelButton_Click.Text = "Выгрузить результаты в Excel";
            ExportToExcelButton_Click.UseVisualStyleBackColor = true;
            ExportToExcelButton_Click.Click += ExportToExcelButton_Click_Click;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.Connection = null;
            sqlCommand1.Notification = null;
            sqlCommand1.Transaction = null;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(699, 756);
            Controls.Add(ExportToExcelButton_Click);
            Controls.Add(CalculateButton);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Расчет тепловых потерь через печные окна";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ListBox listBox1;
        private Label label;
        private GroupBox groupBox2;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox1;
        private Label label1;
        private Label label3;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox5;
        private Label label5;
        private GroupBox groupBox3;
        private Label label9;
        private TextBox textBox8;
        private Label label8;
        private TextBox textBox7;
        private Label label7;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox11;
        private Label label11;
        private TextBox textBox10;
        private Label label10;
        private TextBox textBox9;
        private Button CalculateButton;
        private Label label12;
        private TextBox textBox12;
        private Button ExportToExcelButton_Click;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}
