using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using AvaloniaControls.Verification;

[Activity(Label = "Kit verification", Theme = "@android:style/Theme.Material.Light.NoActionBar", MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) => base.CustomizeAppBuilder(builder).WithInterFont();
}
