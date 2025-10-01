namespace Nicat777
{
    public partial class Form1 : Form
    {
        double eded1, eded2, result;
        string operation;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Box.Text.Length > 1)
                Box.Text = Box.Text.Substring(0, Box.Text.Length - 1);
            else
                Box.Text = "0";
        }

        private void eded0_click_Click(object sender, EventArgs e)
        {
            if (Box.Text != "0")
                Box.Text += "0";
        }

        private void eded1_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "1";
            else Box.Text += "1";
        }

        private void eded2_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "2";
            else Box.Text += "2";
        }

        private void eded3_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "3";
            else Box.Text += "3";
        }

        private void eded4_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "4";
            else Box.Text += "4";
        }

        private void eded5_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "5";
            else Box.Text += "5";
        }

        private void eded6_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "6";
            else Box.Text += "6";
        }

        private void eded7_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "7";
            else Box.Text += "7";
        }

        private void eded8_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "8";
            else Box.Text += "8";
        }

        private void eded9_click_Click(object sender, EventArgs e)
        {
            if (Box.Text == "0") Box.Text = "9";
            else Box.Text += "9";
        }

        private void CE_click_Click(object sender, EventArgs e)
        {
            Box.Text = "0";
            eded1 = eded2 = result = 0;
        }

        private void sqrt_click_Click(object sender, EventArgs e)
        {
            double val = double.Parse(Box.Text);

            if (val >= 0)
                Box.Text = Math.Sqrt(val).ToString();
            else
                Box.Text = "Error";
        }

        private void qaliq_Click(object sender, EventArgs e)
        {
            eded1 = double.Parse(Box.Text);
            operation = "%";
            Box.Text = "";
        }

        private void plus_Click(object sender, EventArgs e)
        {
            eded1 = double.Parse(Box.Text);
            operation = "+";
            Box.Text = "";
        }

        private void mines_Click(object sender, EventArgs e)
        {
            eded1 = double.Parse(Box.Text);
            operation = "-";
            Box.Text = "";
        }

        private void times_Click(object sender, EventArgs e)
        {
            eded1 = double.Parse(Box.Text);
            operation = "x";
            Box.Text = "";
        }

        private void divide_Click(object sender, EventArgs e)
        {
            eded1 = double.Parse(Box.Text);
            operation = "/";
            Box.Text = "";
        }

        private void dot_Click(object sender, EventArgs e)
        {
            if (!Box.Text.Contains("."))
                Box.Text += ".";
        }

        private void equal_Click(object sender, EventArgs e)
        {
            eded2 = double.Parse(Box.Text);

            if (operation == "+")
                result = eded1 + eded2;
            else if (operation == "-")
                result = eded1 - eded2;
            else if (operation == "x")
                result = eded1 * eded2;
            else if (operation == "/")
                result = eded1 / eded2;
            else if (operation == "%")
                result = eded1 % eded2;

            Box.Text = result.ToString();
        }
    }
}
