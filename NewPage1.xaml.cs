using System.Collections.ObjectModel;
using System.Linq;

namespace mtel_app;

public partial class NewPage1 : ContentPage
{
    private ObservableCollection<int> grades = new ObservableCollection<int>();

    public NewPage1()
    {
        InitializeComponent();
        GradesList.ItemsSource = grades;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnGradeEntryCompleted(object sender, EventArgs e)
    {
        AddGrade();
    }

    private void AddGrade()
    {
        bool valid = int.TryParse(GradeEntry.Text, out int grade);

        if (!valid || grade < 1 || grade > 5)
        {
            DisplayAlert("Error", "Grade must be a number between 1 and 5", "OK");
            return;
        }

        grades.Add(grade);
        GradeEntry.Text = "";

        UpdateAverage();
        if (grades.Count == 1)
        {
            FadeOutHint();
        }

    }

    private void OnDeleteGradeClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var grade = (int)button.BindingContext;

        grades.Remove(grade);
        UpdateAverage();
    }

    // ONLY ONE UpdateAverage() method
    private async void UpdateAverage()
    {
        if (grades.Count == 0)
        {
            AverageLabel.Text = "0.00";

            // show hint again
            HintLabel.IsVisible = true;
            await HintLabel.FadeTo(1, 300);

            return;
        }

        double average = grades.Average();
        AverageLabel.Text = average.ToString("0.00");
    }

    private async void FadeOutHint()
    {
        await HintLabel.FadeTo(0, 500);   // fade out over 0.5 seconds
        HintLabel.IsVisible = false;
    }
}
