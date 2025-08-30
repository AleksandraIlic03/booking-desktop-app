using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    public class HelpContentProvider
    {
        public static string GetTopicIcon(string topic) => topic switch
        {
            "Registracija smeštaja" => "🏠",
            "Ocenjivanje gostiju" => "⭐",
            "Upravljanje zahtevima" => "🛠️",
            "Statistika smeštaja" => "📊",
            "Predlozi sistema" => "💡",
            "Forumi i komentari" => "💬",
            "Prijave komentara" => "🚩",
            _ => "ℹ️"
        };

        public static string GetHelpText(string topic) => topic switch
        {
            "Registracija smeštaja" => GetRegistracijaSmestajaText(),
            "Ocenjivanje gostiju" => GetOcenjivanjeGostijuText(),
            "Upravljanje zahtevima" => GetUpravljanjeZahtevaText(),
            "Statistika smeštaja" => GetStatistikaSmestajaText(),
            "Predlozi sistema" => GetPredloziSistemaText(),
            "Forumi i komentari" => GetForumiIKomentariText(),
            "Prijave komentara" => GetPrijaveKomentaraText(),
            _ => ""
        };

        private static string GetRegistracijaSmestajaText() =>
            "Vlasnik može da registruje novi smeštaj unosom sledećih podataka:\n" +
            "1. Naziv smeštaja\n" +
            "2. Lokacija: grad i država\n" +
            "3. Tip: apartman, kuća ili koliba\n" +
            "4. Maksimalan broj gostiju\n" +
            "5. Minimalan broj dana za rezervaciju\n" +
            "6. Broj dana do rezervacije kada je moguće otkazati rezervaciju\n" +
            "7. Slike: vlasnik može dodati jednu ili više slika (putanja slike)";

        private static string GetOcenjivanjeGostijuText() =>
            "Nakon što gost završi boravak, vlasnik može da ga oceni u roku od 5 dana.\n" +
            "Popunjava sledeće kategorije:\n" +
            "• Čistoća (1-5)\n" +
            "• Poštovanje pravila (1-5)\n" +
            "• Dodatni komentar";

        private static string GetUpravljanjeZahtevaText() =>
            "Vlasnik može odobriti ili odbiti zahteve za pomeranje rezervacije.\n" +
            "Prikazuje se dostupnost novih datuma.\n" +
            "Moguće je uneti obrazloženje prilikom odbijanja.\n" +
            "Ako je zahtev odobren, datumi rezervacije se ažuriraju automatski.";

        private static string GetStatistikaSmestajaText() =>
            "Vlasnik bira smeštaj za prikaz statistike.\n" +
            "Po godinama: broj rezervacija, otkazivanja, pomeranja.\n" +
            "Po mesecima prikaz za izabranu godinu.\n" +
            "Prikazuje se zauzetost: broj zauzetih dana / ukupan broj dana.";

        private static string GetPredloziSistemaText() =>
            "Na osnovu statistike, sistem može:\n" +
            "• Predložiti otvaranje novog smeštaja na popularnim lokacijama\n" +
            "• Predložiti zatvaranje na nepopularnim lokacijama";

        private static string GetForumiIKomentariText() =>
            "Forum lokacije omogućava vlasnicima da komentarišu.\n" +
            "Komentari vlasnika su posebno obeleženi.\n" +
            "Forum je koristan ako ima ≥10 komentara vlasnika i ≥20 komentara gostiju.";

        private static string GetPrijaveKomentaraText() =>
            "Vlasnik može prijaviti komentar gosta ako gost nije bio na lokaciji.\n" +
            "Broj prijava je vidljiv svim korisnicima foruma.";
    }
}

