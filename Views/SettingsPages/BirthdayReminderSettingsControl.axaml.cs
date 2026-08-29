using Avalonia.Markup.Xaml;
using BirthdayIsland.Models;
using ClassIsland.Core.Abstractions.Controls;

namespace BirthdayIsland.Views.SettingsPages;

// 提醒提供方设置控件：基类必须为 NotificationProviderControlBase<T>，
// 由 AddNotificationProvider<TProvider, TControl>() 注册为 keyed service。
public partial class BirthdayReminderSettingsControl : NotificationProviderControlBase<BirthdayReminderSettings>
{
    public BirthdayReminderSettingsControl()
    {
        InitializeComponent();

        Loaded += (_, _) => DataContext = Settings;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
