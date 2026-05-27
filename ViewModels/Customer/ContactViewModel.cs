using System.Windows.Input;
using Daio.Services;

namespace Daio.ViewModels.Customer;

public class ContactViewModel : BaseViewModel
{
    readonly INavigationService _nav;

    public string CompanyAddress { get; } = "Str. Constructorilor nr. 15, Cluj-Napoca, jud. Cluj";
    public string Phone { get; } = "+40 264 123 456";
    public string ContactEmail { get; } = "contact@daio.ro";
    public string WorkingHours { get; } = "Luni–Vineri: 08:00–18:00\nSâmbătă: 08:00–14:00\nDuminică: Închis";

    public ICommand CallCommand { get; }
    public ICommand EmailCommand { get; }
    public ICommand SendMessageCommand { get; }

    public ContactViewModel(INavigationService navigationService)
    {
        Title = "Contact";
        _nav = navigationService;

        CallCommand = new Command(async () =>
        {
            try
            {
                PhoneDialer.Default.Open("+40264123456");
            }
            catch
            {
                await Application.Current!.Windows[0].Page!
                    .DisplayAlertAsync("Info", "Apelarea nu este disponibilă pe acest dispozitiv.", "OK");
            }
        });

        EmailCommand = new Command(async () =>
        {
            try
            {
                var message = new EmailMessage
                {
                    Subject = "Contact Daio Construct",
                    To = new List<string> { "contact@daio.ro" }
                };
                await Email.Default.ComposeAsync(message);
            }
            catch
            {
                await Application.Current!.Windows[0].Page!
                    .DisplayAlertAsync("Info", "Clientul de email nu este disponibil pe acest dispozitiv.", "OK");
            }
        });

        SendMessageCommand = new Command(async () =>
            await _nav.NavigateToAsync("customer/sendmessage"));
    }
}
