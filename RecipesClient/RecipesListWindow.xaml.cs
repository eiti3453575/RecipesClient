using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using RecipesEntities;

namespace RecipesClient;

public partial class RecipesListWindow : Window
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7291/") };

    public RecipesListWindow()
    {
        InitializeComponent();
        Loaded += Window_Loaded;
    }

    // בעת טעינת החלון: קריאת GET לשרת
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            RecipesGrid.ItemsSource = await _http.GetFromJsonAsync<List<Recipe>>("api/recipes");
        }
        catch (Exception ex)
        {
            MessageBox.Show("אין חיבור לשרת: " + ex.Message);
        }
    }
}