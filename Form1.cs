namespace Forms6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCount_Click(object sender, EventArgs e)
        {
            int[] arr = new int[10];

            // Читаем числа из 10 полей
            for (int i = 0; i < 10; i++)
            {
                if (!int.TryParse(txtInput[i].Text, out arr[i]))
                {
                    MessageBox.Show("Ошибка ввода в поле " + (i + 1));
                    return;
                }
            }

            listResult.Items.Clear();

            for (int i = 0; i < 10; i++)
            {
                bool povtor = false;
                for (int k = 0; k < i; k++)
                {
                    if (arr[k] == arr[i])
                    {
                        povtor = true;
                        break;
                    }
                }

                if (povtor) continue;

                int count = 0;
                for (int j = 0; j < 10; j++)
                {
                    if (arr[j] == arr[i])
                        count++;
                }

                string word = "раз";
                if (count == 1) word = "раз";
                else if (count < 5) word = "раза";

                listResult.Items.Add($"Число {arr[i]} встречается {count} {word}");
            }
        }
    }
}
