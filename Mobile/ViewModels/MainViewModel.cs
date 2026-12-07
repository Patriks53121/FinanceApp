using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile.Data;
using Mobile.Models;

namespace Mobile.ViewModels;


public partial class MainViewModel : ObservableObject
{
    private readonly FeedbackService _feedbackService;
    public MainViewModel(FeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [RelayCommand]
    async Task<FeedbackModel?> LeaveFeedback()
    {
        FeedbackModel feedback = new FeedbackModel();
        feedback.Username = "Maui app";
        feedback.Email = "Maui@App.com";
        feedback.Description = "This is a test feedback from the Maui app.";
        feedback.Rating = 5;

        try
        {
            return await _feedbackService.CreateFeedbackAsync(feedback);
        }
        catch (TaskCanceledException)
        {
            await ShowAlert("Error", "The server took too long to respond. Please try again.");
        }
        catch (HttpRequestException ex)
        {
            await ShowAlert("Error", ex.StatusCode is null
                ? "Could not connect to the server."
                : $"The server returned an error ({(int)ex.StatusCode}).");
        }
        catch (Exception ex)
        {
            await ShowAlert("Error", $"Something went wrong: {ex.Message}");
        }

        return null;
    }

    private static Task ShowAlert(string title, string message) =>
        Shell.Current?.DisplayAlertAsync(title, message, "OK") ?? Task.CompletedTask;
}
