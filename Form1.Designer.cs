namespace Forms6
{
    partial class Form1
    {
        private TextBox[] txtInput = new TextBox[10];
    private ListBox listResult;

    private void InitializeComponent()
    {
        this.Text = "Задача 6: Подсчет дубликатов";
        this.Size = new Size(450, 400);
        this.StartPosition = FormStartPosition.CenterScreen;

        Label lbl = new Label();
        lbl.Text = "Введите 10 чисел:";
        lbl.Location = new Point(20, 20);
        lbl.Size = new Size(150, 20);
        lbl.Font = new Font("Arial", 10, FontStyle.Bold);

        txtInput[0] = new TextBox();
        txtInput[0].Location = new Point(20, 50);
        txtInput[0].Size = new Size(60, 20);

        txtInput[1] = new TextBox();
        txtInput[1].Location = new Point(90, 50);
        txtInput[1].Size = new Size(60, 20);

        txtInput[2] = new TextBox();
        txtInput[2].Location = new Point(160, 50);
        txtInput[2].Size = new Size(60, 20);

        txtInput[3] = new TextBox();
        txtInput[3].Location = new Point(230, 50);
        txtInput[3].Size = new Size(60, 20);

        txtInput[4] = new TextBox();
        txtInput[4].Location = new Point(300, 50);
        txtInput[4].Size = new Size(60, 20);

        txtInput[5] = new TextBox();
        txtInput[5].Location = new Point(20, 85);
        txtInput[5].Size = new Size(60, 20);

        txtInput[6] = new TextBox();
        txtInput[6].Location = new Point(90, 85);
        txtInput[6].Size = new Size(60, 20);

        txtInput[7] = new TextBox();
        txtInput[7].Location = new Point(160, 85);
        txtInput[7].Size = new Size(60, 20);

        txtInput[8] = new TextBox();
        txtInput[8].Location = new Point(230, 85);
        txtInput[8].Size = new Size(60, 20);

        txtInput[9] = new TextBox();
        txtInput[9].Location = new Point(300, 85);
        txtInput[9].Size = new Size(60, 20);

        for (int i = 0; i < 10; i++)
        {
            this.Controls.Add(txtInput[i]);
        }

        Button btnCount = new Button();
        btnCount.Text = "Подсчитать";
        btnCount.Location = new Point(20, 130);
        btnCount.Size = new Size(150, 30);
        btnCount.Click += BtnCount_Click;

        listResult = new ListBox();
        listResult.Location = new Point(20, 170);
        listResult.Size = new Size(380, 150);
        listResult.Font = new Font("Consolas", 10);

        this.Controls.Add(lbl);
        this.Controls.Add(btnCount);
        this.Controls.Add(listResult);
    }
}
}