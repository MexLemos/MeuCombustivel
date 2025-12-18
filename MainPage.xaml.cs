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
                double precoAlcool = Convert.ToDouble(txt_etanol.Text);
                double precoGasolina = Convert.ToDouble(txt_gasolina.Text);
                string decisao = "";
                if (precoAlcool <= (precoGasolina * 0.7))
                {
                    decisao = "Abasteça com Álcool que compensa";
                }
                else
                {
                    decisao = "Abasteça com Gasolina que compensa";
                }
                DisplayAlert("Resultado:", decisao, "Ok");
            }
            catch (FormatException)
            {
                DisplayAlert("Informação:","Por favor, insira valores válidos para os preços.","Ok");
            }
            catch (Exception ex)
            {
                DisplayAlert("Porras!", ex.Message , "Fechar.");
            }
        }

    } 
}
