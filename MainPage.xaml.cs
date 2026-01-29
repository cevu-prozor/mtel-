namespace mtel_app
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

        }
        
        

        private async void OnPageOneClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewPage1));
        }

        private async void OnPageTwoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewPage2));
        }

    }
}
