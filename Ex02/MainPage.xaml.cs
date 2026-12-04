namespace Ex02
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        int contador = 0;
        private void btnSumar1_Clicked(object? sender, EventArgs e)
        {
            contador++;
            lblNumero.Text = Convert.ToString(contador);
        }

        private void btnRestar1_Clicked(object? sender, EventArgs e)
        {
            if (contador - 1 <= 0)
            {
                contador = 0;
                lblNumero.Text = Convert.ToString(contador);
            }
            else
            {
                contador--;
                lblNumero.Text = Convert.ToString(contador);
            }
        }

        private void btnReset_Clicked(object? sender, EventArgs e)
        {
            contador = 0;
            lblNumero.Text = Convert.ToString(contador);
        }
    }
}
