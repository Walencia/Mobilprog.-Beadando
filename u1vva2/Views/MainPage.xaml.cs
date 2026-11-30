
using u1vva2.ViewModels;

namespace u1vva2.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel viewModel;

        public MainPage()
        {
            viewModel = new MainViewModel();

            InitializeComponent();

            BindingContext = viewModel;
        }

        private async void OnGetLocationClicked(
            object? sender, EventArgs e)
        {
            await viewModel.GetLocationAsync();
        }

        private void OnAccelerometerToggled(
            object? sender, ToggledEventArgs e)
        {
            if (e.Value)
                viewModel.StartAccelerometer();
            else
                viewModel.StopAccelerometer();
        }

        private void OnCompassToggled(
            object? sender, ToggledEventArgs e)
        {
            if (e.Value)
                viewModel.StartCompass();
            else
                viewModel.StopCompass();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (AccelerometerSwitch.IsToggled)
                viewModel.StartAccelerometer();

            if (CompassSwitch.IsToggled)
                viewModel.StartCompass();
        }

        protected override void OnDisappearing()
        {
            viewModel.StopAccelerometer();
            viewModel.StopCompass();

            base.OnDisappearing();
        }
    }
}
