using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Services;

namespace LaboratorAnalizeMobile.Services;

public class ProgramareReminderService
{
    private readonly IProgramareService _programareService;
    private readonly INotificationService _notification;

    public ProgramareReminderService(IProgramareService programareService, INotificationService notification)
    {
        _programareService = programareService;
        _notification = notification;
    }

    public async Task CheckTomorrowAppointmentsAsync()
    {
        var all = await _programareService.GetAllAsync();
        var tomorrow = DateTime.Today.AddDays(1);

        var count = all.Count(p => p.DataOra.Date == tomorrow);

        if (count > 0)
        {
            // MODIFICARE AICI:
            // 1. Am schimbat .NotifyAsync în .Show
            // 2. Am șters cuvântul 'await' pentru că Show returnează 'void' (nu este Task)
            _notification.Show(
                "Reminder programări",
                $"Ai {count} programări mâine ({tomorrow:dd.MM.yyyy})."
            );
        }
    }
}