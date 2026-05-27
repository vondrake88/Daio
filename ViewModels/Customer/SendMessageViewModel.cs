using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class SendMessageViewModel : BaseViewModel
{
    readonly IAuthService _auth;
    readonly INavigationService _nav;
    readonly IMessageService _messages;

    string _name = "";
    string _email = "";
    string _subject = "";
    string _body = "";

    public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
    public string SenderEmail { get => _email; set { _email = value; OnPropertyChanged(); } }
    public string Subject { get => _subject; set { _subject = value; OnPropertyChanged(); } }
    public string Body { get => _body; set { _body = value; OnPropertyChanged(); } }

    public ICommand SendCommand { get; }

    public SendMessageViewModel(IAuthService authService, INavigationService navigationService, IMessageService messageService)
    {
        Title = "Trimite Mesaj";
        _auth = authService;
        _nav = navigationService;
        _messages = messageService;

        if (_auth.IsAuthenticated && _auth.CurrentUser != null)
        {
            Name = _auth.CurrentUser.Name;
            SenderEmail = _auth.CurrentUser.Email;
        }

        SendCommand = new Command(async () => await SendAsync(), () => !IsBusy);
    }

    async Task SendAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(SenderEmail) ||
            string.IsNullOrWhiteSpace(Subject) || string.IsNullOrWhiteSpace(Body))
        {
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Completați toate câmpurile.", "OK");
            return;
        }

        IsBusy = true;
        try
        {
            await Task.Delay(500); // brief UI feedback moment

            var success = await _messages.SendMessageAsync(Name, SenderEmail, Subject, Body);
            if (success)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Succes", "Mesajul a fost trimis!", "OK");
                await _nav.GoBackAsync();
            }
            else
            {
                await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Eroare", "Nu s-a putut trimite mesajul. Încercați din nou.", "OK");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
