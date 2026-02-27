using System;
using System.Drawing;
using System.Windows.Forms;

namespace _1._1
{
    public partial class Form1 : Form
    {
        private TextBox[] txtInput = new TextBox[10];
        private ListBox listResult;

        public Form1()
        {
            this.Text = "Задача 6: Подсчет дубликатов";
            this.Size = new Size(450, 400);

            Label lbl = new Label() { Text = "Введите 10 чисел:", Location = new Point(20, 20), Size = new Size(150, 20) };

            for (int i = 0; i < 10; i++)
            {
                txtInput[i] = new TextBox()
                {
                    Location = new Point(20 + (i % 5) * 70, 50 + (i / 5) * 30),
                    Size = new Size(60, 20)
                };
                this.Controls.Add(txtInput[i]);
            }

            Button btnCount = new Button() { Text = "Подсчитать", Location = new Point(20, 130), Size = new Size(150, 30) };
            btnCount.Click += BtnCount_Click;

            listResult = new ListBox() { Location = new Point(20, 170), Size = new Size(380, 150) };

            this.Controls.Add(lbl);
            this.Controls.Add(btnCount);
            this.Controls.Add(listResult);
        }

        private void BtnCount_Click(object sender, EventArgs e)
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++)
            {
                if (!int.TryParse(txtInput[i].Text, out arr[i]))
                {
                    MessageBox.Show("Ошибка ввода");
                    return;
                }
            }

            bool[] counted = new bool[10];
            listResult.Items.Clear();

            for (int i = 0; i < 10; i++)
            {
                if (counted[i]) continue;

                int count = 1;
                for (int j = i + 1; j < 10; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                        counted[j] = true;
                    }
                }
                listResult.Items.Add($"Число {arr[i]} встречается {count} раз(а)");
            }
        }
    }
}