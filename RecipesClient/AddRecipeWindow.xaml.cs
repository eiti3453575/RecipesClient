using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using RecipesEntities;

namespace RecipesClient;

public partial class AddRecipeWindow : Window
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7291/") };

    public AddRecipeWindow()
    {
        InitializeComponent();
        Loaded += Window_Loaded;
    }

    // טעינת הקטגוריות לרשימה, מתוך המתכונים שבשרת
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var recipes = await _http.GetFromJsonAsync<List<Recipe>>("api/recipes");
            CategoryBox.ItemsSource = recipes!
                .Select(r => r.Category!)
                .DistinctBy(c => c.Id)
                .ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show("אין חיבור לשרת: " + ex.Message);
        }
    }

    // שמירה: קריאת POST לשרת
    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (NameBox.Text == "" || CategoryBox.SelectedValue == null
            || !int.TryParse(TimeBox.Text, out int minutes))
        {
            MessageBox.Show("יש למלא שם, זמן הכנה (מספר) וקטגוריה");
            return;
        }

        var recipe = new Recipe
        {
            Name = NameBox.Text,
            Instructions = InstructionsBox.Text,
            PrepTimeMinutes = minutes,
            CategoryId = (int)CategoryBox.SelectedValue,
            Notes = NotesBox.Text
        };

        try
        {
            var response = await _http.PostAsJsonAsync("api/recipes", recipe);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("המתכון נשמר!");
                Close();
            }
            else
            {
                MessageBox.Show("השמירה נכשלה: " + response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("אין חיבור לשרת: " + ex.Message);
        }
    }
}