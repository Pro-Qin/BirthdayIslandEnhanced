using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BirthdayIsland.Models;
using BirthdayIsland.Services;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Abstractions.Services.NotificationProviders;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Models.Notification;
using Microsoft.Extensions.Logging;

namespace BirthdayIsland.Services.NotificationProviders;

/// <summary>
/// 生日提醒提供方。
///
/// 在设定的每日时刻（或每次上课时）检查“今天是否有人过生日”：
/// 有则在主界面弹出生日提醒；若今天没有人过生日，则默认不触发（不生效）。
/// </summary>
[NotificationProviderInfo(
    "27D3443D-44D0-4253-8563-23F2BAB7236B",
    "生日提醒",
    "\uE7C1",
    "今天有人过生日时，在设定时间（或上课时）弹出祝福提醒")]
public class BirthdayReminderProvider : NotificationProviderBase<BirthdayReminderSettings>
{
    private readonly BirthdayDataService _dataService;
    private readonly ILessonsService _lessonsService;
    private readonly ILogger<BirthdayReminderProvider> _logger;

    private Timer? _dailyTimer;
    private DateTime _lastFiredDate = DateTime.MinValue;
    private readonly object _fireLock = new();
    private bool _disposed;

    public BirthdayReminderProvider(
        BirthdayDataService dataService,
        ILessonsService lessonsService,
        ILogger<BirthdayReminderProvider> logger)
    {
        _dataService = dataService;
        _lessonsService = lessonsService;
        _logger = logger;

        // 提醒提供方由寄主服务托管，生命周期与宿主一致；在此订阅事件并启动每日检查。
        _lessonsService.OnClass += LessonsServiceOnOnClass;

        _dailyTimer = new Timer(_ => DailyTick(), null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
    }

    private void DailyTick()
    {
        var settings = Settings;
        if (settings == null || !settings.Enabled || settings.TriggerOnClassStart)
            return;

        var now = DateTime.Now;

        if (TryParseTime(settings.ReminderTime, out var target))
        {
            var todayTarget = now.Date.Add(target);
            // 在设定的时刻前后 1 分钟内触发，且今天有生日
            if (now >= todayTarget && now < todayTarget.AddMinutes(1))
            {
                TryFireForDay(now);
            }
        }
    }

    private void TryFireForDay(DateTime now)
    {
        lock (_fireLock)
        {
            if (now.Date == _lastFiredDate)
                return;

            var today = _dataService.GetTodayBirthdays(now.Date);
            if (today.Count == 0)
                return;

            _lastFiredDate = now.Date;
        }

        ShowBirthdayNotification(_dataService.GetTodayBirthdays(now.Date).Select(p => p.Name).ToList());
    }

    private void LessonsServiceOnOnClass(object? sender, EventArgs e)
    {
        var settings = Settings;
        if (settings == null || !settings.Enabled || !settings.TriggerOnClassStart)
            return;

        var now = DateTime.Now;
        TryFireForDay(now);
    }

    private void ShowBirthdayNotification(System.Collections.Generic.List<string> names)
    {
        var settings = Settings!;
        bool showNames = settings.ShowNames && names.Count > 0;
        string namesText = string.Join("、", names);

        string mask = settings.MaskText;
        string overlay = settings.OverlayText.Replace("{names}", showNames ? namesText : $"{names.Count} 人");

        try
        {
            ShowNotification(new NotificationRequest
            {
                MaskContent = NotificationContent.CreateTwoIconsMask(mask),
                OverlayContent = NotificationContent.CreateSimpleTextContent(overlay)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "发送生日提醒失败");
        }
    }

    private static bool TryParseTime(string time, out TimeSpan result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(time))
            return false;
        return TimeSpan.TryParse(time, out result);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;

        _lessonsService.OnClass -= LessonsServiceOnOnClass;
        _dailyTimer?.Dispose();
        _dailyTimer = null;
    }
}
