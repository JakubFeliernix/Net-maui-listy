namespace listy_cz1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            Title = "Lista  Epstein";

            List<LSnazw> listaAbsztaina = new List<LSnazw>()
            {
                new LSnazw{Imie = "Arkadiusz", Nazwikso = "Waliczek"},
                 new LSnazw{Imie = "Dariusz", Nazwikso = "Waliczek"},
                  new LSnazw{Imie = "Mariusz", Nazwikso = "Waliczek"},
                   new LSnazw{Imie = "Kanariusz", Nazwikso = "Waliczek"},
            };
            Mojalista.ItemsSource = listaAbsztaina;

        }

        public class LSnazw
        {
            public string Imie { get; set; }
            public string Nazwikso { get; set; }
        }

        private async void wybranozlisty(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is LSnazw mlista)
            {
                await DisplayAlertAsync("Wybrano Element", $"Imie: {mlista.Imie} \n Nazwisko: {mlista.Nazwikso}", "ok");
            }
        }
    }
}
