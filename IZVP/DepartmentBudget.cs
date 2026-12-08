#:property TargetFramework=net10.0-windows
#:property UseWPF=true
#:property OutputType=WinExe
#:property PublishAot=false

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

class Program
{
    [STAThread]
    static void Main()
    {
        var expenses = new (string Category, decimal Amount)[]
        {
            ("Оренда", 3000m),
            ("Зв’язок", 500m),
            ("Матеріали", 250m)
        };

        var window = new Window
        {
            Title = "Бюджет відділу",
            Width = 320,
            Height = 250
        };

        var panel = new StackPanel { Margin = new Thickness(10) };
        var listBox = new ListBox { Height = 100 };
        var checkBox = new CheckBox { Content = "Понад 500 грн" };
        var label = new Label();

        panel.Children.Add(listBox);
        panel.Children.Add(checkBox);
        panel.Children.Add(label);
        window.Content = panel;

        void UpdateExpenses()
        {
            var visible = expenses.Where(e =>
                checkBox.IsChecked != true || e.Amount > 500m).ToArray();

            listBox.Items.Clear();
            foreach (var e in visible)
                listBox.Items.Add($"{e.Category} — {e.Amount} грн");

            label.Content = $"Підсумок: {visible.Sum(e => e.Amount)} грн";
        }

        checkBox.Checked += (s, e) => UpdateExpenses();
        checkBox.Unchecked += (s, e) => UpdateExpenses();

        UpdateExpenses();
        new Application().Run(window);
    }
}
