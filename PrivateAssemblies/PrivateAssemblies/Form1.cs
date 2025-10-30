using System;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace PrivateAssemblies
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbOperator.Items.AddRange(new string[] { "+", "-", "*", "/" });
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                float num1 = float.Parse(textBox1.Text);
                float num2 = float.Parse(textBox2.Text);
                string op = cbOperator.Text;
                float result = 0;

                if (op == "+") result = BasicComputation.Addition(num1, num2);
                else if (op == "-") result = BasicComputation.Subtraction(num1, num2);
                else if (op == "*") result = BasicComputation.Multiplication(num1, num2);
                else if (op == "/") result = BasicComputation.Division(num1, num2);

                textBox3.Text = $"Total:{Environment.NewLine}{result}";
            }
            catch
            {
                MessageBox.Show("Invalid input. Please enter valid numbers.");
            }
        }
    }
}
