using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BirthdayIsland.Models;
using BirthdayIsland.ViewModels;

namespace BirthdayIsland.Views.SettingsPages;

/// <summary>
/// 新增/编辑人员的模态对话框窗口。
/// </summary>
public partial class BirthdayPersonEditorDialog : Window
{
    public BirthdayPersonEditorViewModel ViewModel { get; }

    /// <summary>确认后返回的人员；取消或关闭为 null。</summary>
    public BirthdayPerson? Result { get; private set; }

    public BirthdayPersonEditorDialog(BirthdayPerson? source)
    {
        InitializeComponent();
        ViewModel = new BirthdayPersonEditorViewModel(source);
        DataContext = ViewModel;
    }

    private void OnConfirmClick(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanConfirm)
            return;

        Result = ViewModel.BuildPerson();
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e) => Close();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
