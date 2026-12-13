using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.Kit.Tests.RecipeSamples;

public sealed record Person(string Name, string Initials, string Team, bool IsArchived);

// Minimal binding host for the dropdown recipe's application-owned data.
public sealed class PeopleViewModel : ObservableObject
{
    public Person[] People { get; } =
    [
        new("Alex Morgan", "AM", "Design", false),
        new("Grace Hopper", "GH", "Engineering", true),
    ];
    private Person? _owner;
    public Person? Owner { get => _owner; set => SetProperty(ref _owner, value); }
}
