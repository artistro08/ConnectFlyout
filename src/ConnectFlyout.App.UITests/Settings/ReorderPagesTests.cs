using Microsoft.UI.Xaml.Controls;
using ConnectFlyout.App.Views.Settings;

namespace ConnectFlyout.App.UITests.Settings;

[TestClass]
public sealed class ReorderPagesTests
{
    private TestRig _rig = null!;

    [TestCleanup]
    public Task Cleanup() => UiHost.RunAsync(async () =>
    {
        await UiHost.ClearAsync();
        _rig?.Dispose();
    });

    private static ListView DragList(Page page)
    {
        var list = VisualTree.Descendants<ListView>(page).Single();
        Assert.IsTrue(list.CanReorderItems && list.CanDragItems && list.AllowDrop, "The list must be drag-reorderable.");
        return list;
    }

    [TestMethod]
    public Task ReorderHeadphonesListsThemInOrderAndSavesAMove() => UiHost.RunAsync(async () =>
    {
        _rig = new TestRig();
        _rig.Source.Report(TestRig.Xm6);
        _rig.Source.Report(TestRig.Xm4);
        var vm = _rig.SettingsVm;
        var (frame, devices) = await Pages.OpenAsync<DevicesPage>(_rig.Context);
        VisualTree.Invoke(VisualTree.Descendants<Button>(devices).Single(each => each.Content as string == "Reorder"));
        await UiHost.IdleAsync();
        var page = (ReorderDevicesPage)frame.Content;
        await Pages.LoadedAsync(page);
        var list = DragList(page);
        Assert.AreNotSame(vm.Headsets, list.ItemsSource, "The drag must work on a copy, not the list the flyout shows.");
        Assert.AreEqual(2, list.Items.Count);

        // What a drop does: the list removes the dragged row from its copy and inserts it again,
        // then the page applies and saves the order
        var order = page.Order;
        var dragged = order[1];
        order.RemoveAt(1);
        order.Insert(0, dragged);
        vm.SaveHeadsetOrder(order);
        Assert.AreSame(dragged, vm.Headsets[0]);
        await UiHost.IdleAsync();
        CollectionAssert.AreEqual(new[] { "AC:80:0A:00:00:04", "AC:80:0A:00:00:06" }, _rig.Settings.HeadsetOrder.ToList());
        Assert.AreEqual("WH-1000XM4", VisualTree.Descendants<TextBlock>((ListViewItem)list.ContainerFromIndex(0)).Last().Text);

        VisualTree.Invoke(VisualTree.Descendants<Button>(page).Single(each => each.Content as string == "Done"));
        await UiHost.IdleAsync();
        Assert.IsInstanceOfType<DevicesPage>(frame.Content);
    });

    [TestMethod]
    public Task ReorderHeadphonesFollowsHeadphonesThatComeAndGo() => UiHost.RunAsync(async () =>
    {
        _rig = new TestRig();
        _rig.Source.Report(TestRig.Xm6);
        _rig.Source.Report(TestRig.Xm4);
        var vm = _rig.SettingsVm;
        var (_, page) = await Pages.OpenAsync<ReorderDevicesPage>(_rig.Context);

        // Unpaired and paired again while the page is open: a new view model for the same headphones
        _rig.Source.Remove(TestRig.Xm4.Id);
        await UiHost.IdleAsync();
        Assert.AreEqual(1, page.Order.Count);
        _rig.Source.Report(TestRig.Xm4);
        await UiHost.IdleAsync();
        CollectionAssert.AreEqual(vm.Headsets.ToList(), page.Order.ToList());
    });

    [TestMethod]
    public Task ReorderScenesListsThemInOrderAndSavesAMove() => UiHost.RunAsync(async () =>
    {
        _rig = new TestRig();
        var vm = _rig.SettingsVm;
        var (frame, scenes) = await Pages.OpenAsync<ScenesPage>(_rig.Context);
        VisualTree.Invoke(VisualTree.Descendants<Button>(scenes).Single(each => each.Content as string == "Reorder"));
        await UiHost.IdleAsync();
        var page = (ReorderScenesPage)frame.Content;
        await Pages.LoadedAsync(page);
        var list = DragList(page);
        Assert.AreNotSame(vm.Scenes, list.ItemsSource, "The drag must work on a copy, not the list the Scenes page shows.");

        // What a drop does, as for the headphones
        var order = page.Order;
        var dragged = order[2];
        order.RemoveAt(2);
        order.Insert(0, dragged);
        vm.SaveSceneOrder(order);
        Assert.AreSame(dragged, vm.Scenes[0]);
        await UiHost.IdleAsync();
        CollectionAssert.AreEqual(new[] { "Aware", "Focus", "Office" }, _rig.Settings.Scenes.Select(scene => scene.Name).ToList());
        Assert.AreEqual("Aware", VisualTree.Descendants<TextBlock>((ListViewItem)list.ContainerFromIndex(0)).Last().Text);

        VisualTree.Invoke(VisualTree.Descendants<Button>(page).Single(each => each.Content as string == "Done"));
        await UiHost.IdleAsync();
        Assert.IsInstanceOfType<ScenesPage>(frame.Content);
    });
}
