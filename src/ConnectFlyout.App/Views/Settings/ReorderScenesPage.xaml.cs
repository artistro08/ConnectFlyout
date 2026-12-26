using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using ConnectFlyout.Presentation.ViewModels;

namespace ConnectFlyout.App.Views.Settings;

/// <summary>
/// Drag-to-reorder list of the scenes; each drag saves the new order. Done goes back.
/// </summary>
/// <remarks>
/// The list drags its own copy of the scenes, not the shared list the Scenes page also shows:
/// see <see cref="SettingsViewModel.SaveSceneOrder"/>.
/// </remarks>
public sealed partial class ReorderScenesPage : SettingsPageBase
{
    public ReorderScenesPage()
    {
        InitializeComponent();
    }

    public ObservableCollection<SceneEditorViewModel> Order { get; } = [];

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        // Copy The Current Order
        foreach (var scene in ViewModel.Scenes)
        {
            Order.Add(scene);
        }
    }

    private void OnDragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args) => ViewModel.SaveSceneOrder(Order);

    private void OnDoneClick(object sender, RoutedEventArgs e) => Frame.GoBack();
}
