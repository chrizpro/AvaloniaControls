using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaControls.Kit.Tests.RecipeSamples;
using Xunit;
using KitDialog = AvaloniaControls.Kit.Controls.Dialog;

namespace AvaloniaControls.Kit.Tests;

public class RecipeTests
{
    [AvaloniaFact]
    public void Settings_recipe_validates_and_clears_stale_feedback()
    {
        var model = new SettingsViewModel { DisplayName = "" };
        var window = Show(new SettingsRecipeView { DataContext = model });
        try
        {
            model.SaveCommand.Execute(null);
            Assert.Equal("Enter a display name.", model.DisplayNameError);
            Dispatcher.UIThread.RunJobs();
            var field = window.GetVisualDescendants().OfType<Controls.TextField>().Single();
            Assert.Equal(model.DisplayNameError, field.ErrorText);
            model.DisplayName = "Alex";
            Assert.Null(model.DisplayNameError);
            model.SaveCommand.Execute(null);
            Assert.Equal("Settings are ready to save.", model.Status);
            model.DisplayName = "Morgan";
            Assert.Equal("", model.Status);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Profile_recipe_blocks_close_until_save_finishes()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var model = new ProfileViewModel(_ => completion.Task);
        model.OpenEditorCommand.Execute(null);
        var view = new ProfileRecipeView { DataContext = model };
        var window = Show(view);
        try
        {
            var saving = model.SaveCommand.ExecuteAsync(null);
            Dispatcher.UIThread.RunJobs();
            var dialog = view.GetVisualDescendants().OfType<KitDialog>().Single();
            Assert.True(model.IsSaving);
            Assert.False(model.CancelCommand.CanExecute(null));
            Assert.False(dialog.Close());
            Assert.True(dialog.IsOpen);
            completion.SetResult();
            await saving;
            Dispatcher.UIThread.RunJobs();
            Assert.False(model.IsSaving);
            Assert.False(model.IsEditorOpen);
            Assert.False(dialog.IsOpen);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Profile_recipe_preserves_editor_on_validation_or_save_failure()
    {
        var model = new ProfileViewModel(_ => Task.FromException(new InvalidOperationException("Private service detail")));
        model.OpenEditorCommand.Execute(null);
        model.Name = "";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.Equal("Enter a name before saving.", model.SaveError);
        model.Name = "Alex";
        await model.SaveCommand.ExecuteAsync(null);
        Assert.True(model.IsEditorOpen);
        Assert.False(model.IsSaving);
        Assert.Equal("Could not save. Try again.", model.SaveError);
        Assert.DoesNotContain("Private", model.SaveError);
    }

    [AvaloniaFact]
    public async Task Report_recipe_retains_successful_content_when_refresh_fails()
    {
        var calls = 0;
        var report = new Report("All checks passed.");
        var model = new ReportViewModel(() => ++calls == 1
            ? Task.FromResult<Report?>(report)
            : Task.FromException<Report?>(new InvalidOperationException()));
        var window = Show(new ReportRecipeView { DataContext = model });
        try
        {
            await model.RefreshCommand.ExecuteAsync(null);
            Assert.Same(report, model.CurrentReport);
            await model.RefreshCommand.ExecuteAsync(null);
            Assert.Same(report, model.CurrentReport);
            Assert.True(model.HasError);
            Assert.False(model.IsLoading);
            Assert.False(model.IsRefreshing);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task Report_recipe_distinguishes_initial_loading_and_refreshing()
    {
        var first = new TaskCompletionSource<Report?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var next = new TaskCompletionSource<Report?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var model = new ReportViewModel(() => ++calls == 1 ? first.Task : next.Task);
        var loading = model.RefreshCommand.ExecuteAsync(null);
        Assert.True(model.IsLoading);
        Assert.False(model.IsRefreshing);
        first.SetResult(new Report("Current content"));
        await loading;
        var refreshing = model.RefreshCommand.ExecuteAsync(null);
        Assert.False(model.IsLoading);
        Assert.True(model.IsRefreshing);
        next.SetResult(null);
        await refreshing;
        Assert.Null(model.CurrentReport);
        Assert.False(model.IsRefreshing);
        Assert.False(model.HasError);
    }

    [AvaloniaFact]
    public void Subclass_recipe_preserves_events_and_cancels_bound_state_changes()
    {
        var dialog = new SavingDialog { IsSaving = true };
        var closing = 0;
        dialog.Closing += (_, _) => closing++;
        dialog.Open();
        Assert.False(dialog.Close());
        dialog.IsOpen = false;
        Assert.True(dialog.IsOpen);
        Assert.Equal(2, closing);
        dialog.IsSaving = false;
        Assert.True(dialog.Close());
        Assert.Equal(3, closing);
    }

    [AvaloniaFact]
    public void Custom_items_recipe_keeps_presentation_and_selection_policy_separate()
    {
        var model = new PeopleViewModel();
        var view = new PeopleRecipeView { DataContext = model };
        var window = Show(view);
        try
        {
            var picker = view.GetVisualDescendants().OfType<Controls.Dropdown>().Single();
            picker.CanSelectItem = item => item is Person { IsArchived: false };
            picker.SetCurrentValue(Controls.Dropdown.SelectedItemProperty, model.People[0]);
            Assert.Same(model.People[0], picker.SelectedItem);
            picker.SetCurrentValue(Controls.Dropdown.SelectedItemProperty, model.People[1]);
            Assert.Same(model.People[0], picker.SelectedItem);
            Assert.Same(model.People[0], model.Owner);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Local_theme_recipe_changes_only_opted_in_buttons()
    {
        var view = new ThemeRecipeView { DataContext = new SettingsViewModel() };
        var window = Show(view);
        try
        {
            var buttons = view.GetVisualDescendants().OfType<Controls.Button>().ToArray();
            Assert.Equal(2, buttons.Length);
            Assert.Equal(Controls.ButtonVariant.Outlined, buttons[0].Variant);
            Assert.False(buttons[0].IsRippleEnabled);
            Assert.Equal(Controls.ControlSize.Small, buttons[0].Size);
            Assert.NotEqual(Controls.ButtonVariant.Outlined, buttons[1].Variant);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Touch_layout_recipe_renders_at_phone_width()
    {
        var view = new TouchRecipeView { DataContext = new SettingsViewModel() };
        var window = Show(view);
        try
        {
            Assert.True(view.Bounds.Width <= 390);
            Assert.Contains(view.GetVisualDescendants(), control => control is WrapPanel);
        }
        finally { window.Close(); }
    }

    private static Window Show(Control content)
    {
        var window = new Window { Width = 390, Height = 700, Content = content };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }
}
