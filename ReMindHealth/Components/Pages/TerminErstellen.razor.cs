using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;

namespace ReMindHealth.Components.Pages
{
    public partial class TerminErstellen
    {
        [Inject] private NavigationManager NavigationManager { get; set; } = default!;

        private string titel = "";
        private DateTime datum = DateTime.Today; // Standard: Heute
        private TimeOnly? uhrzeit = new TimeOnly(14, 30); // Standard: 14:30
        private string notiz = "";

        private async Task Speichern()
        {
            if (uhrzeit == null)
            {
                Console.WriteLine("Uhrzeit fehlt");
                return;
            }

            DateTime terminDatum = datum.Date.Add(uhrzeit.Value.ToTimeSpan());
            Console.WriteLine($"Termin gespeichert: {titel}, {terminDatum}, Notiz: {notiz}");
            await Task.Delay(300);
            NavigationManager.NavigateTo("/kalender");
        }

        private async Task Loeschen()
        {
            Console.WriteLine("Termin gelöscht");
            await Task.CompletedTask;
            NavigationManager.NavigateTo("/kalender");
        }
    }
}

