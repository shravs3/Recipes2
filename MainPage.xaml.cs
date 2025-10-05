using Recipes2.Models;

namespace Recipes2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        RecipeCollectionView.ItemsSource = GetRecipes();
    }

    private List<Recipe> GetRecipes()
    {
        return new List<Recipe>
        {
            new Recipe {
                Title="Tea", Category="Drink", PrepTime="10 min",
                Description="Tea is a fragrant, comforting beverage made by steeping cured or fresh leaves of the Camellia sinensis plant in hot water.",
                Ingredients="Water, Milk, Sugar, Tea leaves",
                Instructions="Boil Water & Spices, Add Tea Leaves, Add Milk & Sugar, Simmer & Strain.",
                ImageUrl="https://plus.unsplash.com/premium_photo-1674406481284-43eba097a291?q=80&w=1170&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="Wada", Category="Breakfast", PrepTime="25 min",
                Description="Deep-fried savory lentil donuts.",
                Ingredients="Urad dal, Ginger, Green chili, Curry leaves",

                Instructions="Grind soaked dal, shape into donuts, deep fry until golden.",
                ImageUrl="https://images.unsplash.com/photo-1730191843435-073792ba22bc?q=80&w=927&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="Puri", Category="Breakfast", PrepTime="15 min",
                Description="Puffed golden fried wheat bread.",
                Ingredients="Wheat flour, Salt, Water, Oil",
                Instructions="Knead dough, roll into discs, deep fry until puffed.",
                ImageUrl="https://images.unsplash.com/photo-1605719161691-5d9771fc144f?q=80&w=2642&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            },
            new Recipe {
                Title="Roti", Category="Lunch", PrepTime="10 min",
                Description="Soft whole wheat flatbread cooked on a griddle.",
                Ingredients="Wheat flour, Water, Salt",
                Instructions="Knead dough, roll into circles, cook on hot tawa until golden.",
                ImageUrl="https://images.unsplash.com/photo-1600935926387-12d9b03066f0?q=80&w=987&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
            }
        };
    }

    private async void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selectedRecipe != null)
        {
            await Navigation.PushAsync(new RecipeDetails(selectedRecipe));
        }
    }
}
