﻿using System;
using BirthdayIsland.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BirthdayIsland.ViewModels;

/// <summary>
/// 新增/编辑人员对话框的模型。持有临时可编辑字段，确认后产出 <see cref="BirthdayPerson"/>。
/// </summary>
public partial class BirthdayPersonEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _birthdayText = string.Empty;

    [ObservableProperty]
    private string _className = string.Empty;

    [ObservableProperty]
    private string _remark = string.Empty;

    [ObservableProperty]
    private string _error = string.Empty;

    [ObservableProperty]
    private bool _canConfirm;

    public BirthdayPersonEditorViewModel(BirthdayPerson? source)
    {
        if (source != null)
        {
            Name = source.Name;
            BirthdayText = source.Birthday.ToString("yyyy-MM-dd");
            ClassName = source.ClassName ?? string.Empty;
            Remark = source.Remark ?? string.Empty;
        }

        PropertyChanged += (_, _) => Validate();
        Validate();
    }

    private void Validate()
    {
        var trimmed = Name?.Trim() ?? string.Empty;
        var birthday = TryParseBirthday(BirthdayText);

        Error = trimmed.Length == 0
            ? "请输入姓名。"
            : !birthday.HasValue
                ? "生日格式不正确，请使用 yyyy-MM-dd（如 2008-03-27）。"
                : string.Empty;

        CanConfirm = trimmed.Length > 0 && birthday.HasValue;
    }

    private static DateTime? TryParseBirthday(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        return DateTime.TryParse(text.Trim(), out var dt) ? dt.Date : null;
    }

    public BirthdayPerson BuildPerson()
    {
        var birthday = TryParseBirthday(BirthdayText)!.Value;
        return new BirthdayPerson
        {
            Name = Name.Trim(),
            Birthday = birthday,
            RawBirthday = birthday.ToString("yyyy-M-d"),
            ClassName = string.IsNullOrWhiteSpace(ClassName) ? null : ClassName.Trim(),
            Remark = string.IsNullOrWhiteSpace(Remark) ? null : Remark.Trim()
        };
    }
}
