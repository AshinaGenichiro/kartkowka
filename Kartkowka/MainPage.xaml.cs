using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace Kartkowka
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void calculate(object? sender, EventArgs e)
        {
            double money = 0;
            double result = 0;
            bool isMoneyCorrect = false;
            bool isCurrencyCorrect = false;
            bool is2CurrencyCorrect = false;
            string walutaDocelowa = "";
            string walutaZrodlowa = "";
            double EurToPLN = 4.50;
            double USDToPLN = 4.10;
            double GBPToPLN = 5.20;
            if(walutaZrodlowa==walutaDocelowa )
            {
                ResultLabel.Text = "";
                ErrorLabel.Text = "Waluty musa być rózne";
            }

            if (WalutaDocelowa.SelectedIndex >= 0 )
            {
                walutaDocelowa = WalutaDocelowa.SelectedItem.ToString();
                is2CurrencyCorrect = true;
            }else
            { 
                ErrorLabel.Text = "Wybierz walutę docelową";
                ResultLabel.Text = "";

            }
            if (WalutaZrodlowa.SelectedIndex >= 0 )
            {
                 walutaZrodlowa = WalutaZrodlowa.SelectedItem.ToString();
                 isCurrencyCorrect = true;
               
            }else
            {
                ErrorLabel.Text = "Wybierz walutę źródłową";
                ResultLabel.Text = "";

            }
            if(!string.IsNullOrWhiteSpace(AmonutLabel.Text))
            {
                if (double.Parse(AmonutLabel.Text) >= 1)
                {
                    money = double.Parse(AmonutLabel.Text);
                    isMoneyCorrect = true;
                }
            }
            else
            {
                ErrorLabel.Text = "Podaj  poprawną kwotę";
                ResultLabel.Text = "";
            }

            if (walutaZrodlowa != walutaDocelowa && isCurrencyCorrect && is2CurrencyCorrect && isMoneyCorrect)
            {
                ErrorLabel.Text = "";
                //PLN -------------------------------------------
              if(walutaDocelowa == "PLN")
               {
                    if(walutaZrodlowa == "EUR")
                    {
                        result = Math.Round(money * EurToPLN, 2); 
                    }
                    if(walutaZrodlowa == "GBP")
                    {
                        result = Math.Round(money * GBPToPLN, 2);

                    }
                    if(walutaZrodlowa == "USD")
                    {
                        result = Math.Round(money * USDToPLN, 2);
                    }

                }
                //---------------EUR----------------------------------
                if (walutaDocelowa == "EUR")
                {
                    if (walutaZrodlowa == "PLN")
                    {
                        result = Math.Round(money / EurToPLN,2);
                    }
                    if (walutaZrodlowa == "GBP")
                    {
                        result = (money * GBPToPLN);
                        result = Math.Round(result / EurToPLN, 2);

                    }
                    if (walutaZrodlowa == "USD")
                    {
                        result = money * USDToPLN;
                        result = Math.Round(result / EurToPLN, 2);
                    }

                }
                //-------------------------------USD---------------------------------
                if (walutaDocelowa == "USD")
                {
                    if (walutaZrodlowa == "PLN")
                    {
                       result = Math.Round(money / USDToPLN, 2);
                    }
                    if (walutaZrodlowa == "GBP")
                    {
                        result = (money * GBPToPLN);
                        result = Math.Round(result / USDToPLN, 2);

                    }
                    if (walutaZrodlowa == "EUR")
                    {
                        result = money * EurToPLN;
                        result = Math.Round(result / USDToPLN ,2);
                    }
                }
                //------------------------GBP----------------------
                if (walutaDocelowa == "GBP")
                {
                    if (walutaZrodlowa == "PLN")
                    {
                        result = Math.Round(money / GBPToPLN, 2);
                        
                    }
                    if (walutaZrodlowa == "USD")
                    {
                        result = (money * USDToPLN);
                        result = Math.Round(result / GBPToPLN, 2);
                    }
                    if (walutaZrodlowa == "EUR")
                    {
                        result = money * EurToPLN;
                        result = Math.Round(result / GBPToPLN,2 );
                    }

                }
                ResultLabel.Text = $"{money} {walutaZrodlowa} = {result} {walutaDocelowa}";
            }
           
        }
    }
}

/*
 * 
 * 
 * **************************************************
nazwa funkcji:         <calculate>
opis funkcji:          <Funkcja sprawdza popranowść danych oraz oblicza wymiane walut>
parametry:             <object? sender, EventArgs e - typowe parametry do uzywania danych
zwracany typ i opis:   <brak>
autor:                 <Kacper z >
**************************************************
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 * 
 */
