using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demopodgot060426.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System.Linq;
using System.Threading.Tasks;

namespace demopodgot060426;

public partial class ProductWindow : Window
{
    public ProductWindow()
    {
        InitializeComponent();
        GetProduct();
    }

    public ProductWindow(User user)
    {
        InitializeComponent();
        GetProduct();
        PullFilter();
    }

    public void GetProduct()
    {
        var ctx = new SchetinkinContext();
        var tovar = ctx.Products.Include(x => x.Category)
            .Include(x => x.Postavshik)
            .Include(x => x.Proizvoditel).ToList();

        if (FilterBox.SelectedIndex != -1 && FilterBox.SelectedIndex != 0)
        {
            tovar = tovar.Where(x => x.Category.Name == FilterBox.SelectedItem.ToString()).ToList();
        }


        tovarList.ItemsSource = tovar;
    }

    public void PullFilter()
    {
        var ctx = new SchetinkinContext();
        var categoryList = ctx.Categories.Select(x => x.Name).ToList();
        categoryList.Add("Все");
        FilterBox.ItemsSource = categoryList.OrderByDescending(x => x == "Все");
    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetProduct();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetProduct();
    }

    private void FilterBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetProduct();
    }

    private void tovarList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }

    private async void Delete_Button(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        int idProduct = (int)(sender as Button)!.Tag!;
        var ctx = new SchetinkinContext();
        var product = ctx.Products.FirstOrDefault(x => x.Id == idProduct);

        var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Вы хотите удалить элемент?",
            MsBox.Avalonia.Enums.ButtonEnum.YesNo,
            MsBox.Avalonia.Enums.Icon.Question);

        var result = await message.ShowAsync();

        if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
        {
            ctx.Products.Remove(product!);
            ctx.SaveChanges();
        }

        GetProduct();
    }
}