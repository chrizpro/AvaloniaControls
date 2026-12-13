# Custom dropdown items

**Goal:** choose a project owner from a list of people. The default dropdown behavior is right, but
each person needs an avatar, a name, and a team. Archived people may appear for context but must not
be selected through the control's interaction API.

## Replace the item presentation

```csharp
public sealed record Person(string Name, string Initials, string Team, bool IsArchived);
```

```xml
<kit:Dropdown x:Name="OwnerPicker" Label="Project owner"
              PlaceholderText="Choose a person"
              ItemsSource="{Binding People}"
              SelectedItem="{Binding Owner, Mode=TwoWay}">
  <kit:Dropdown.ItemTemplate>
    <DataTemplate DataType="models:Person">
      <Grid ColumnDefinitions="Auto,*" ColumnSpacing="12">
        <kit:Avatar Initials="{Binding Initials}" />
        <StackPanel Grid.Column="1" Spacing="2">
          <TextBlock Text="{Binding Name}" FontWeight="SemiBold" />
          <TextBlock Text="{Binding Team}" TextWrapping="Wrap" />
          <TextBlock Text="Archived — unavailable"
                     IsVisible="{Binding IsArchived}" />
        </StackPanel>
      </Grid>
    </DataTemplate>
  </kit:Dropdown.ItemTemplate>
</kit:Dropdown>
```

`People` is your collection and `Owner` is a notifying selected-person property. The template changes
item appearance; it does not replace selection, keyboard handling, or the compact picker presentation.
Keep item content non-interactive unless you have deliberately designed how nested buttons and
dropdown selection should share input.

## Compose the selection rule

After the view has loaded, configure the named picker:

```csharp
OwnerPicker.CanSelectItem = item => item is Person { IsArchived: false };
```

The dropdown checks this delegate when its selection changes and restores the last committed item
when the candidate is rejected. This is a UI selection rule, not validation for every use of your
domain model: validate externally supplied `Owner` values in your application as well. It also does
not automatically provide a disabled explanation, so the template explicitly identifies archived people.

When this rule is shared, assign the same pure predicate to several pickers. A full policy interface
is not required for one decision. If you create a specialized control later, first confirm the
relevant control actually has the override hook you intend to use.

## Check keyboard and touch paths

Try an active person and an archived person using the keyboard, pointer, and phone-sized playground.
Keep the explanation readable without hover. If the whole item layout changes, confirm the selected
item still presents clearly when the picker is closed.

Related: [Dropdown](/components/dropdown), [Avatar](/components/avatar),
[Extending controls](/guide/extending-controls).
