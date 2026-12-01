using System.Linq;
using EmeraudeCombat;
using Xunit;

public class RulesTests
{
    [Fact]
    public void Porcupine_on_skeleton_shows_one_number_per_type()
    {
        // Porcupine niveau 4 : 50 contondant (squelette faible ×1,5), 63 perforant (squelette résistant ×0,5).
        var parts = new[]
        {
            new DamagePart(Category.Weak, 50f, 75f),
            new DamagePart(Category.Resistant, 63f, 31.5f),
        };
        var split = Rules.Split(parts, 106.5f);
        Assert.NotNull(split);
        Assert.Equal(new[] { Category.Weak, Category.Resistant }, split.Select(p => p.Category));
        Assert.Equal(new[] { 75f, 31.5f }, split.Select(p => p.Amount));
    }

    [Fact]
    public void Single_type_keeps_the_game_number()
    {
        var parts = new[]
        {
            new DamagePart(Category.Weak, 50f, 75f),
            new DamagePart(Category.Normal, 0f, 0f),
        };
        Assert.Null(Rules.Split(parts, 75f));
    }

    [Fact]
    public void Absent_types_are_left_out()
    {
        var parts = new[]
        {
            new DamagePart(Category.Normal, 0f, 0f),
            new DamagePart(Category.Weak, 50f, 75f),
            new DamagePart(Category.Normal, 0.001f, 0.001f),
            new DamagePart(Category.Resistant, 63f, 31.5f),
        };
        Assert.Equal(2, Rules.Split(parts, 106.5f).Count);
    }

    [Fact]
    public void Type_reduced_to_zero_is_hidden()
    {
        // Hache de fer sur un squelette : tranchant compté, coupe réduite à 0 → un seul chiffre, celui du jeu.
        var parts = new[]
        {
            new DamagePart(Category.Normal, 60f, 60f),
            new DamagePart(Category.Resistant, 40f, 0f),
        };
        Assert.Null(Rules.Split(parts, 60f));
    }

    [Fact]
    public void Zero_part_is_hidden_but_the_others_still_split()
    {
        var parts = new[]
        {
            new DamagePart(Category.Weak, 50f, 75f),
            new DamagePart(Category.Resistant, 63f, 31.5f),
            new DamagePart(Category.Resistant, 20f, 0f),
        };
        var split = Rules.Split(parts, 106.5f);
        Assert.Equal(new[] { 75f, 31.5f }, split.Select(p => p.Amount));
    }

    [Fact]
    public void Total_that_does_not_match_keeps_the_game_number()
    {
        // Un autre mod a changé les dégâts entre les résistances et l'affichage.
        var parts = new[]
        {
            new DamagePart(Category.Weak, 50f, 75f),
            new DamagePart(Category.Resistant, 63f, 31.5f),
        };
        Assert.Null(Rules.Split(parts, 120f));
    }

    [Fact]
    public void Float_rounding_is_tolerated()
    {
        var parts = new[]
        {
            new DamagePart(Category.Weak, 33.3f, 49.95f),
            new DamagePart(Category.Resistant, 41.1f, 20.55f),
        };
        Assert.NotNull(Rules.Split(parts, 70.5f + 0.0001f));
    }
}
