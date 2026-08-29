using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using BirthdayIsland.Models;
using ClassIsland.Shared.Helpers;

namespace BirthdayIsland.Services;

public class BirthdayDataService
{
    private readonly string _configPath;

    /// <summary>数据变化（导入 / 删除 / 清空 / 设置变更）后触发，供组件与设置页刷新。</summary>
    public event EventHandler? DataChanged;

    public ObservableCollection<BirthdayPerson> People { get; } = new();

    public BirthdayPluginConfig Config { get; private set; } = new();

    public DateTime? LastImportTime => Config.LastImportTime;

    public string? LastImportFileName => Config.LastImportFileName;

    // 入口类 Plugin 会被注册进 IoC，可直接注入以获取插件配置目录。
    public BirthdayDataService(Plugin plugin)
    {
        _configPath = Path.Combine(plugin.PluginConfigFolder, "birthdays.json");
        Load();
    }

    public IReadOnlyList<BirthdayPerson> GetTodayBirthdays(DateTime? date = null)
    {
        var today = (date ?? DateTime.Now).Date;
        return People.Where(p => IsBirthdayToday(p.Birthday, today)).ToList();
    }

    public int GetTodayBirthdayCount(DateTime? date = null) => GetTodayBirthdays(date).Count;

    /// <summary>覆盖导入：清空现有数据并写入新数据。</summary>
    public void AddOrReplacePeople(IEnumerable<BirthdayPerson> people, string? fileName = null)
    {
        People.Clear();
        foreach (var person in people)
            People.Add(person);

        Config.LastImportTime = DateTime.Now;
        Config.LastImportFileName = fileName;
        Save();
    }

    public void RemovePerson(BirthdayPerson person)
    {
        if (People.Remove(person))
            Save();
    }

    /// <summary>新增一个人。若同名已存在，则更新其信息并存盘。</summary>
    public void AddPerson(BirthdayPerson person)
    {
        // 更新 RawBirthday 为空时用解析后的日期补一个可读文本，便于展示。
        NormalizeRawBirthday(person);

        var existing = People.FirstOrDefault(p =>
            string.Equals(p.Name, person.Name, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Birthday = person.Birthday;
            existing.RawBirthday = person.RawBirthday;
            existing.ClassName = person.ClassName;
            existing.Remark = person.Remark;
        }
        else
        {
            People.Add(person);
        }

        Save();
    }

    /// <summary>更新指定人员的信息（按对象引用或姓名匹配），用于编辑后落盘。</summary>
    public void UpdatePerson(BirthdayPerson person)
    {
        NormalizeRawBirthday(person);

        // 优先按引用匹配；否则按姓名（不区分大小写）匹配。
        var existing = People.Contains(person)
            ? person
            : People.FirstOrDefault(p =>
                string.Equals(p.Name, person.Name, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            existing.Birthday = person.Birthday;
            existing.RawBirthday = person.RawBirthday;
            existing.ClassName = person.ClassName;
            existing.Remark = person.Remark;
        }
        else
        {
            People.Add(person);
        }

        Save();
    }

    private static void NormalizeRawBirthday(BirthdayPerson person)
    {
        if (string.IsNullOrWhiteSpace(person.RawBirthday))
        {
            person.RawBirthday = person.Birthday.ToString("yyyy-M-d");
        }
    }

    public void Clear()
    {
        People.Clear();
        Save();
    }

    public void SetLeapDayDisplayMode(LeapDayDisplayMode mode)
    {
        Config.LeapDayDisplayMode = mode;
        Save();
    }

    public void Load()
    {
        try
        {
            // 文件不存在时 ConfigureFileHelper 会返回默认实例（自动创建空配置）。
            Config = ConfigureFileHelper.LoadConfig<BirthdayPluginConfig>(_configPath) ?? new BirthdayPluginConfig();
        }
        catch (Exception)
        {
            // JSON 损坏：回退到空配置，避免插件崩溃。
            Config = new BirthdayPluginConfig();
        }

        People.Clear();
        foreach (var person in Config.People)
            People.Add(person);

        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Save()
    {
        Config.People = People.ToList();
        try
        {
            ConfigureFileHelper.SaveConfig(_configPath, Config);
        }
        catch (Exception)
        {
            // 落盘失败（权限 / 占用）时不抛出，仅保留内存数据。
        }

        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    private bool IsBirthdayToday(DateTime birthday, DateTime today)
    {
        // 闰日特殊处理
        if (birthday.Month == 2 && birthday.Day == 29)
        {
            if (DateTime.IsLeapYear(today.Year))
                return today.Month == 2 && today.Day == 29;

            return Config.LeapDayDisplayMode switch
            {
                LeapDayDisplayMode.ShowOnFeb28WhenNonLeapYear => today.Month == 2 && today.Day == 28,
                LeapDayDisplayMode.ShowOnMar1WhenNonLeapYear => today.Month == 3 && today.Day == 1,
                _ => false // OnlyOnFeb29
            };
        }

        // 普通情况：只比较月、日
        return birthday.Month == today.Month && birthday.Day == today.Day;
    }
}