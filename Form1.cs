namespace AI_Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Load sample data
            var sampleData = new SentimentModel.ModelInput();
            sampleData.Col0 = textBox1.Text;

            //Load model and predict output
            var result = SentimentModel.Predict(sampleData).PredictedLabel;
            if (result == 0)
            {
                textBox2.Text = "Negative";
            }
            else
            {
                textBox2.Text = "Positive";
            }
        }
    }
}
