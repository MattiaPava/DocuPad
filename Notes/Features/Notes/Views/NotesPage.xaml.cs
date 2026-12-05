namespace Features.Notes.Views;

using Microsoft.Maui.Controls;
using Features.Notes.ViewModels;

/// <summary>
/// View for notes list and management
/// </summary>
public partial class NotesPage : ContentPage
{
    public NotesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Load notes when page appears
        if (BindingContext is NotesViewModel viewModel)
        {
            // Load notebooks and notes
        }
    }
}
