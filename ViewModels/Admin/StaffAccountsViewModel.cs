using System.Collections.ObjectModel;
using System.Windows.Input;
using Daio.Models;

namespace Daio.ViewModels.Admin;

public class StaffAccountsViewModel : BaseViewModel
{
    public ObservableCollection<User> StaffMembers { get; } = new();

    public ICommand AddStaffCommand { get; }

    public StaffAccountsViewModel()
    {
        Title = "Conturi Personal";
        AddStaffCommand = new Command(async () =>
            await Application.Current!.Windows[0].Page!.DisplayAlertAsync("Adaugă Personal", "Funcție în dezvoltare.", "OK"));
        LoadStaff();
    }

    void LoadStaff()
    {
        StaffMembers.Add(new User { Id = "s1", Name = "Administrator", Email = "admin@daio.ro", Phone = "0700000002", Role = UserRole.Admin });
        StaffMembers.Add(new User { Id = "s2", Name = "Personal Daio", Email = "staff@daio.ro", Phone = "0700000003", Role = UserRole.Staff });
    }
}
