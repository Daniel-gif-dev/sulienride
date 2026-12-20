using System.Collections.ObjectModel;

namespace SulienRide.ViewModels;

public class HomeViewModel
{
    public ObservableCollection<string> CampusStops { get; } =
    [
        "Boys' Hostel",
        "Girls' Hostel",
        "Congo",
        "Ubangi",
        "Nile House",
        "Niger",
        "Volta",
        "Clinic",
        "Turkish Village"
    ];
}
