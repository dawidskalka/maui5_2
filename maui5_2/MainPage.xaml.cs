namespace maui5_2;

public partial class MainPage : ContentPage
{

    public string NazwaProduktu { get; set; }
    public double CenaProduktu { get; set; }
    public string OpisProduktu { get; set; }

    public MainPage()
    {
        InitializeComponent();


        NazwaProduktu = "Bezprzewodowe Słuchawki";
        CenaProduktu = 299.99;
        OpisProduktu = "Wysokiej jakości słuchawki z aktywną redukcją szumów (ANC) i baterią starczającą na 30 godzin pracy.";


        this.BindingContext = this;
    }
}