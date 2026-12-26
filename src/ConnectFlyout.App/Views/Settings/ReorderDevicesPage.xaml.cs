using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using ConnectFlyout.Presentation.ViewModels;

namespace ConnectFlyout.App.Views.Settings;

/// <summary>
/// Drag-to-reorder list of the headphones; each drag saves the new order. Done goes back.
/// </summary>
/// <remarks>
/// The list drags its own copy of the headphones, not the shared list the flyout also shows:
/// see <see cref="SettingsViewModel.SaveHeadsetOrder"/>.
/// </remarks>
public sealed partial class ReorderDevicesPage : SettingsPageBase
{
    public ReorderDevicesPage()
    {
        InitializeComponent();
    }

    public ObservableCollection<HeadsetViewModel> Order { get; } = [];

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        // Copy The Current Order
        foreach (var headset in ViewModel.Headsets)
        {
            Order.Add(headset);
        }
        ViewModel.Headsets.CollectionChanged += OnHeadsetsChanged;
    }

    protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        ViewModel.Headsets.CollectionChanged -= OnHeadsetsChanged;
        base.OnNavigatedFrom(e);
    }

    // Headphones paired or removed while the page is open. Moves are this page's own saves.
    private void OnHeadsetsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Move)
        {
            return;
        }
        foreach (var headset in e.OldItems?.OfType<HeadsetViewModel>() ?? [])
        {
            Order.Remove(headset);
        }
        foreach (var headset in e.NewItems?.OfType<HeadsetViewModel>() ?? [])
        {
            Order.Insert(Math.Min(e.NewStartingIndex, Order.Count), headset);
        }
    }

    private void OnDragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args) => ViewModel.SaveHeadsetOrder(Order);

    private void OnDoneClick(object sender, RoutedEventArgs e) => Frame.GoBack();
}
