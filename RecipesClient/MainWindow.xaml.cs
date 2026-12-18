using System.Windows;

namespace RecipesClient;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        new AddRecipeWindow().ShowDialog();
    }

    private void ListButton_Click(object sender, RoutedEventArgs e)
    {
        new RecipesListWindow().ShowDialog();
    }
}