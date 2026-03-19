namespace zad5_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            // 1. Валидный треугольник
            Triangle t1 = new Triangle(3, 4, 5);

            // 2. Невалидный треугольник
            Triangle t2 = new Triangle(1, 2, 4);

            listBox1.Items.Clear();

            // Первый
            listBox1.Items.Add(t1.PrintSides());
            listBox1.Items.Add("Существует: " + t1.IsValid());
            listBox1.Items.Add("");

            // Второй
            listBox1.Items.Add(t2.PrintSides());
            listBox1.Items.Add("Существует: " + t2.IsValid());
        }
    }
}
