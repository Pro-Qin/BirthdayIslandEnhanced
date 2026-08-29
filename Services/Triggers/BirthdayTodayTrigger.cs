using System;
using ClassIsland.Core.Abstractions.Automation;
using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Attributes;
using BirthdayIsland.Models;
using BirthdayIsland.Services;
using Microsoft.Extensions.Logging;

namespace BirthdayIsland.Services.Triggers;

/// <summary>
/// “今天是否有人过生日”触发器。
///
/// 这是一个 ClassIsland 自动化触发器，可被用在“规则集 / 触发器”等条件选择中
/// （即设置里那个基于触发器判断的“是否隐藏”场景）。
/// 满足条件（今天有生日）时触发 <see cref="Trigger"/>，不满足时触发 <see cref="TriggerRevert"/>。
/// </summary>
[TriggerInfo(
    "2E0B33B2-4D8E-490D-86DE-8BA612C7E549",
    "今天是否有人过生日",
    "\uE7C1")] // 图标字形（生日/蛋糕类）
public class BirthdayTodayTrigger : TriggerBase<BirthdayTodayTriggerSettings>
{
    private readonly BirthdayDataService _dataService;
    private readonly ILessonsService _lessonsService;
    private readonly ILogger<BirthdayTodayTrigger> _logger;

    private DateTime _lastCheckedDate = DateTime.MinValue;
    private bool _lastState;

    public BirthdayTodayTrigger(
        BirthdayDataService dataService,
        ILessonsService lessonsService,
        ILogger<BirthdayTodayTrigger> logger)
    {
        _dataService = dataService;
        _lessonsService = lessonsService;
        _logger = logger;
    }

    public override void Loaded()
    {
        _dataService.DataChanged += OnDataChanged;
        _lessonsService.PostMainTimerTicked += OnTimerTicked;
        Revaluate(force: true);
    }

    public override void UnLoaded()
    {
        _dataService.DataChanged -= OnDataChanged;
        _lessonsService.PostMainTimerTicked -= OnTimerTicked;
    }

    private void OnDataChanged(object? sender, EventArgs e) => Revaluate(force: true);

    private void OnTimerTicked(object? sender, EventArgs e)
    {
        // PostMainTimerTicked 约 50ms 一次，这里按“分钟”节流，避免高频轮询。
        var now = DateTime.Now;
        if ((now - _lastCheckedDate).TotalMinutes < 1)
            return;

        _lastCheckedDate = now;
        Revaluate(force: false);
    }

    private void Revaluate(bool force)
    {
        var today = DateTime.Now.Date;
        bool hasBirthday = _dataService.GetTodayBirthdayCount(today) > 0;

        if (force || hasBirthday != _lastState)
        {
            _lastState = hasBirthday;

            if (hasBirthday)
                Trigger();
            else
                TriggerRevert();
        }
    }
}
