using NameSorterService = DyeDurham.NameSorting.NameSorter;
using Xunit;

namespace NameSorter.Tests;

public sealed class NameSorterTests
{
    [Fact]
    public void Sort_orders_by_surname_then_given_names()
    {
        var input = new[]
        {
            "Janet Parsons",
            "Vaugh Lewis",
            "Adonis Julius Archer",
            "Shelby Nathan Yoder",
            "Marin Alvarez",
            "London Lindsey",
            "Beau Tristan Bentley",
            "Leo Gardner",
            "Hunter Uriah Mathew Clarke",
            "Mikayla Lopez",
            "Frankie Conner Ritter"
        };

        var result = NameSorterService.Sort(input);

        Assert.Equal(
            new[]
            {
                "Marin Alvarez",
                "Adonis Julius Archer",
                "Beau Tristan Bentley",
                "Hunter Uriah Mathew Clarke",
                "Leo Gardner",
                "Vaugh Lewis",
                "London Lindsey",
                "Mikayla Lopez",
                "Janet Parsons",
                "Frankie Conner Ritter",
                "Shelby Nathan Yoder"
            },
            result);
    }

    [Fact]
    public void Sort_compares_multiple_given_names_and_ignores_blank_lines()
    {
        var result = NameSorterService.Sort(new[]
        {
            "alex Morgan Smith",
            "Alex B Morgan Smith",
            "",
            "Alex A Morgan Smith",
            "  Alex Morgan Smith  ",
            "Alex Morgan Smith"
        });

        Assert.Equal(
            new[]
            {
                "Alex A Morgan Smith",
                "Alex B Morgan Smith",
                "alex Morgan Smith",
                "Alex Morgan Smith",
                "Alex Morgan Smith",
            },
            result);
    }

    [Theory]
    [InlineData("OnlyGivenName")]
    [InlineData("One Two Three Four Five")]
    public void Sort_rejects_names_outside_supported_part_count(string invalidName)
    {
        var exception = Assert.Throws<FormatException>(
            () => NameSorterService.Sort(new[] { "Valid Name", invalidName }));

        Assert.Contains("Line 2", exception.Message);
    }
}
