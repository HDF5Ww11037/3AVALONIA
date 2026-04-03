using Avalonia.Controls;
using Avalonia.Interactivity;
using System.IO;
using System.Text.Json;

namespace QWERTY;

public class UserData
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? SurName { get; set; }
    public string? Sex { get; set; }
    public string? Age { get; set; }
}

public partial class MainWindow : Window
{
    private const string FileName = "UserInfo";

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_OnClick_Check(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ErrorName.Text = "";
        ClearName.Text = "";
        
        if (string.IsNullOrWhiteSpace(FirsName.Text) || string.IsNullOrWhiteSpace(LastName.Text))
        {
            ErrorName.Text = "Ошибка: Имя и Фамилия обязательны";
            return;
        }

        if (Male.IsChecked != true && Female.IsChecked != true && Intersex.IsChecked != true)
        {
            ErrorName.Text = "Ошибка: Выберите пол";
            return;
        }

        if (Turn18yo.IsChecked != true && NotTurn18yo.IsChecked != true)
        {
            ErrorName.Text = "Ошибка: Укажите возраст";
            return;
        }

        // 2. Сбор данных в объект
        var Info = new UserData
        {
            FirstName = FirsName.Text,
            LastName = LastName.Text,
            SurName = SurName.Text,
            Sex = Male.IsChecked == true ? "Мужской" : Female.IsChecked == true ? "Женский" : "Другой",
            Age = Turn18yo.IsChecked == true ? "Turn 18" : "Minor"
        };
        
        try
        {
            string jsonString = JsonSerializer.Serialize(Info, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, jsonString);
            
            ClearName.Text = "Данные успешно сохранены в файл!";
        }
        catch (System.Exception ex)
        {
            ErrorName.Text = "Ошибка записи: " + ex.Message;
        }
    }
}
