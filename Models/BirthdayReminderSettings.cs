using CommunityToolkit.Mvvm.ComponentModel;

namespace BirthdayIsland.Models;

/// <summary>
/// 生日提醒提供方的设置。
/// </summary>
public partial class BirthdayReminderSettings : ObservableRecipient
{
    /// <summary>是否启用生日提醒。</summary>
    [ObservableProperty]
    private bool _enabled = true;

    /// <summary>是否在上课（进入时间表上课时间点）时提醒。关闭则只在规定时刻提醒。</summary>
    [ObservableProperty]
    private bool _triggerOnClassStart = true;

    /// <summary>每日提醒触发的时间（24 小时制，HH:mm）。仅在 <see cref="TriggerOnClassStart"/> 为 false 时使用。</summary>
    [ObservableProperty]
    private string _reminderTime = "07:40";

    /// <summary>是否在全屏提醒遮罩中显示生日者姓名。</summary>
    [ObservableProperty]
    private bool _showNames = true;

    /// <summary>遮罩文本。</summary>
    [ObservableProperty]
    private string _maskText = "生日快乐！";

    /// <summary>正文文本模板，可用 {names} 占位。</summary>
    [ObservableProperty]
    private string _overlayText = "今天是 {names} 的生日，别忘了送上祝福哦！";
}
