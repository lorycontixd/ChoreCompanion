using ChoreCompanion.ViewModels;

namespace ChoreCompanion
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel _viewModel;

        public MainPage()
        {
            InitializeComponent();
            _viewModel = new MainPageViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            // Initialize data when the page appears
            await _viewModel.InitializeAsync();
            
            // Refresh overdue status when page appears
            _viewModel.RefreshOverdueStatus();
        }
    }
}
