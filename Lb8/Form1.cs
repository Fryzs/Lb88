using System.Globalization;

namespace Lb8
{
    public partial class Form1 : Form
    {
        // Ланцюжок: менеджер -> бухгалтерія -> директор.
        private readonly Handler manager;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            manager = new ManagerHandler();
            manager.SetNext(new AccountantHandler())
                   .SetNext(new DirectorHandler());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();
            if (title.Length == 0)
            {
                ShowInputError("Введіть назву документа.", textBox1);
                return;
            }

            // Раніше Convert.ToDouble аварійно завершував програму на порожній
            // чи нечисловій сумі. Приймаються і кома, і крапка.
            string amountText = textBox2.Text.Trim().Replace(',', '.');
            if (!double.TryParse(amountText, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount) || amount < 0)
            {
                ShowInputError("Введіть суму — невід'ємне число.", textBox2);
                return;
            }

            listBox1.Items.Clear();
            listBox1.Items.Add($"Document \"{title}\" ({amount} UAH) sent for approval...");
            manager.Handle(new Document(title, amount), line => listBox1.Items.Add(line));
        }

        private void ShowInputError(string message, TextBox field)
        {
            MessageBox.Show(this, message, "Погодження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }
    }
}
