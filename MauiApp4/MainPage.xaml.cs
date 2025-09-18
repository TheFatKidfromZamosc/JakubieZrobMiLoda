namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
       private void Logowanie_Clicked(object sender, EventArgs e)
        {
            string adress = EmailEntry.Text;
            string password = PasswordEntry.Text;
            string password1 = PasswordEntry1.Text;
            if (adress.Contains("@") && adress.Contains("."))
            {
                if(password.Length >= 8 && password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password ==password1 )
                {
                    DisplayAlert("Sukces", "Witaj " + adress + "!", "OK");
                }
                else
                {
                    DisplayAlert("Błąd", "Hasło musi mieć co najmniej 8 znaków, zawierać dużą literę, małą literę, i obydwa hasła mają się zgadzać", "OK");
                }
            }
            else
            {
                DisplayAlert("Błąd", "Niepoprawny adres email.", "OK");
            }
        }

    }
}
