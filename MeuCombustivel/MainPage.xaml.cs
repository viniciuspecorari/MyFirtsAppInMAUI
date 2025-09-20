using System.Xml;

namespace MeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double etanol = Convert.ToDouble(txtEtanol.Text);
                double gasolina = Convert.ToDouble(txtGasolina.Text);

                string msg = "";

                if(etanol <= (gasolina * 0.7))
                {
                    msg = "Etanol compensa mais!";
                }
                else
                {
                    msg = "Gasolina compensa mais!";
                }

                DisplayAlert("Resultado", msg, "Fechar");
            }
            catch (Exception ex)
            {
                DisplayAlert("Ops",ex.Message, "Fechar");                
            }
        }
    }
}
