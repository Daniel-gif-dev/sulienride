using SulienRide.ViewModels;

namespace SulienRide.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
        BindingContext = new HomeViewModel();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        var pickup = PickupPicker.SelectedItem?.ToString();
        var destination = DestinationPicker.SelectedItem?.ToString();

        if (string.IsNullOrWhiteSpace(pickup) ||
            string.IsNullOrWhiteSpace(destination))
        {
            FeedbackLabel.Text = "Choose both a pickup point and a destination.";
            FeedbackLabel.IsVisible = true;
            return;
        }

        if (pickup == destination)
        {
            FeedbackLabel.Text = "Pickup and destination must be different.";
            FeedbackLabel.IsVisible = true;
            return;
        }

        FeedbackLabel.Text = $"Route selected: {pickup} → {destination}. Fare estimation is our next milestone.";
        FeedbackLabel.IsVisible = true;
        await Task.CompletedTask;
    }
}
