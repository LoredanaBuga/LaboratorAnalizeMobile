using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Services;

public class InAppNotificationService : INotificationService
{
    public void Show(string title, string message)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // simplu: alert în aplicație (merge pe toate platformele)
            await Application.Current!.MainPage!.DisplayAlert(title, message, "OK");
        });
    }
}
