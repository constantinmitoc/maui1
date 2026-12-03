namespace Ex01
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();


        }
        bool estaEncesa = false;
        private void btnApaga_Clicked(object? sender, EventArgs e)
        {
            estaEncesa = !estaEncesa;

            if (estaEncesa)
            {
                lblText.Text = "La llum està encesa";
                btnApaga.Text = "Apaga";
            }
            else
            {
                lblText.Text = "La llum està apagada";
                btnApaga.Text = "Encen";
            }
        }
    }
}
