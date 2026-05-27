using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;
using Daio.Services;

namespace Daio.ViewModels.Admin;

public class CustomerListViewModel : BaseViewModel
{
    readonly IAdminUserService _adminUsers;

    public ObservableCollection<User> Customers { get; } = new();

    public ICommand BanToggleCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    public CustomerListViewModel(IAdminUserService adminUserService)
    {
        Title = "Clienți";
        _adminUsers = adminUserService;

        BanToggleCommand = new Command<User>(async user =>
        {
            string action = user.IsBanned ? "deblochezi" : "blochezi";
            string actionTitle = user.IsBanned ? "Deblochează" : "Blochează";

            var confirmed = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                $"{actionTitle} utilizator",
                $"Ești sigur că vrei să {action} contul lui {user.Name}?",
                actionTitle, "Anulează");

            if (!confirmed) return;

            var updated = await _adminUsers.ToggleBanAsync(user.Id);
            var idx = Customers.IndexOf(user);
            Customers.Remove(user);
            if (updated != null)
                Customers.Insert(idx, updated);
            else
            {
                // Optimistic update fallback
                user.IsBanned = !user.IsBanned;
                Customers.Insert(idx, user);
            }
        });

        DeleteCommand = new Command<User>(async user =>
        {
            var confirmed = await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Șterge utilizator",
                $"Ești sigur că vrei să ștergi permanent contul lui {user.Name}? Această acțiune nu poate fi anulată.",
                "Șterge", "Anulează");

            if (confirmed)
            {
                var success = await _adminUsers.DeleteUserAsync(user.Id);
                if (success)
                    Customers.Remove(user);
            }
        });

        RefreshCommand = new Command(async () => await InitializeAsync());
    }

    public async Task InitializeAsync()
    {
        IsBusy = true;
        try
        {
            var result = await _adminUsers.GetCustomersAsync();
            Customers.Clear();
            foreach (var c in result)
                Customers.Add(c);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
