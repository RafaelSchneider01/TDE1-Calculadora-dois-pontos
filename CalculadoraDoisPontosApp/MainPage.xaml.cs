namespace CalculadoraDoisPontosApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void calculateButton_Clicked(object sender, EventArgs e)
        {
            double x1, x2, y1, y2;

            x1 = double.Parse(x1Entry.Text);
            x2 = double.Parse(x2Entry.Text);
            y1 = double.Parse(y1Entry.Text);
            y2 = double.Parse(y2Entry.Text);

            double result = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

            resultTextView.Text = $"Distância: {result:F2}";

        }
    }
}
