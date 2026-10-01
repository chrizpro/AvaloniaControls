using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.ViewModels.Docs;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Views.Docs;

public partial class MorePageView : UserControl
{
    public MorePageView()
    {
        AvaloniaXamlLoader.Load(this);

        // Every menu entry in the page reports itself, so pressing one shows it did something.
        AddHandler(Avalonia.Controls.MenuItem.ClickEvent, (_, e) =>
        {
            if (e.Source is Avalonia.Controls.MenuItem { Header: string header })
            {
                Report($"Chose “{header}”.");
            }
        });

        AddHandler(Avalonia.Controls.Button.ClickEvent, (_, e) =>
        {
            if (e.Source is SpeedDialAction { Content: string action })
            {
                Report($"Chose “{action}”.");
            }
        });

        this.FindControl<Breadcrumb>("Crumbs")!.ItemInvoked += (_, e) => Report($"Went back to “{e.Item}”.");

        var wizard = this.FindControl<Steps>("Wizard")!;
        this.FindControl<KitButton>("WizardBack")!.Command = wizard.BackCommand;
        this.FindControl<KitButton>("WizardNext")!.Command = wizard.NextCommand;

        var tree = this.FindControl<Tree>("Files")!;
        this.FindControl<KitButton>("ExpandAll")!.Click += (_, _) => tree.ExpandAll();
        this.FindControl<KitButton>("CollapseAll")!.Click += (_, _) => tree.CollapseAll();

        var upload = this.FindControl<FileUpload>("Upload")!;
        upload.FileRejected += (_, e) => Report($"Refused {e.Name}: {e.Reason}.");
        upload.FilesAdded += (_, files) => Report($"Added {files.Count} file{(files.Count == 1 ? "" : "s")}.");
    }

    private void Report(string text)
    {
        if (DataContext is MorePageViewModel viewModel)
        {
            viewModel.LastAction = text;
        }
    }
}
