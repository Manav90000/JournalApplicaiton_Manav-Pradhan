using MindFlow.Services;

namespace MindFlow;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new MainPage()) { Title = "MindFlow" };
	}

    protected override void OnResume()
    {
        base.OnResume();
        // Trigger lock if PIN is set
        var notifications = Handler?.MauiContext?.Services.GetService<AppNotificationService>();
        notifications?.RequestLockApp();
    }
}
