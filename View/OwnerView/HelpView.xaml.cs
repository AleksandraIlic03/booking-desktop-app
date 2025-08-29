using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class HelpView : UserControl
    {
        private readonly User _user;
        private readonly MobileHostWindow _hostWindow;
        public List<string> Topics { get; set; }

        public HelpView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            Topics = new List<string>
            {
                "Registracija smeštaja",
                "Ocenjivanje gostiju",
                "Upravljanje zahtevima",
                "Statistika smeštaja",
                "Predlozi sistema",
                "Forumi i komentari",
                "Prijave komentara"
            };

            this.DataContext = this;
            TopicsListBox.SelectedIndex = 0;
            RenderHelpContent(Topics[0]);
            ScrollHelpDocumentToTop();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var signInForm = new SignInForm();
            signInForm.Show();
            Window.GetWindow(this)?.Close();
        }

        private void TopicsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TopicsListBox.SelectedItem is ListBoxItem selectedItem && selectedItem.Content is TextBlock textBlock)
            {
                string topic = textBlock.Text;
                RenderHelpContent(topic);
                ScrollHelpDocumentToTop();
            }
        }

        private void ScrollHelpDocumentToTop()
        {
            HelpScrollViewer?.ScrollToTop();
        }

        private void RenderHelpContent(string topic)
        {
            HelpContentPanel.Children.Clear();

            string icon = GetTopicIcon(topic); // izdvojena metoda
            AddTextBlock($"{icon} {topic}", 20, true); // naslov

            string contentText = GetHelpText(topic);
            AddTextBlock(contentText, 14); // sadržaj
        }

        // Pomoćne metode
        private string GetTopicIcon(string topic) => topic switch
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

        private void AddTextBlock(string text, double fontSize, bool isBold = false)
        {
            HelpContentPanel.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal,
                Foreground = isBold ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#659BB9")) : Brushes.Black,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
        }

        // Glavna metoda sada samo delegira na pomoćne metode
        private string GetHelpText(string topic) => topic switch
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

        // Pomoćne metode za svaki topic
        private string GetRegistracijaSmestajaText() =>
            "Vlasnik može da registruje novi smeštaj unosom sledećih podataka:\n" +
            "1. Naziv smeštaja\n" +
            "2. Lokacija: grad i država\n" +
            "3. Tip: apartman, kuća ili koliba\n" +
            "4. Maksimalan broj gostiju\n" +
            "5. Minimalan broj dana za rezervaciju\n" +
            "6. Broj dana do rezervacije kada je moguće otkazati rezervaciju (podrazumevano: 1 dan)\n" +
            "7. Slike: vlasnik može dodati jednu ili više slika (navodi se putanja slike)";

        private string GetOcenjivanjeGostijuText() =>
            "Nakon što gost završi svoj boravak, vlasnik može da ga oceni u roku od 5 dana.\n" +
            "Sistem svakodnevno šalje podsetnike vlasniku dok ocena ne bude uneta.\n" +
            "Prilikom ocenjivanja, vlasnik popunjava sledeće kategorije:\n" +
            "• Čistoća (1-5)\n" +
            "• Poštovanje pravila (1-5)\n" +
            "• Dodatni komentar";

        private string GetUpravljanjeZahtevaText() =>
            "Vlasnik može odobriti ili odbiti zahteve za pomeranje rezervacije.\n" +
            "Sistem prikazuje da li su traženi novi datumi zauzeti.\n" +
            "Vlasnik može doneti odluku i ako sistem kaže da su datumi zauzeti (npr. zbog otkazivanja van sistema).\n" +
            "Moguće je uneti obrazloženje prilikom odbijanja.\n" +
            "Ako je zahtev odobren, datumi rezervacije se automatski ažuriraju.\n" +
            "Prikazuju se samo zahtevi u poslednjih mesec dana.";

        private string GetStatistikaSmestajaText() =>
            "Vlasnik bira jedan svoj smeštaj za prikaz statistike.\n" +
            "Po godinama: broj rezervacija, broj otkazivanja, broj pomeranja.\n" +
            "Ako izabere godinu – prikaz po mesecima.\n" +
            "Dodatno: prikaz godine/meseca kada je smeštaj bio najviše zauzet.\n" +
            "Zauzetost = broj zauzetih dana / ukupan broj dana (za mesec/godinu).";

        private string GetPredloziSistemaText() =>
            "Na osnovu statistike, sistem može:\n" +
            "• Predložiti otvaranje novog smeštaja na popularnim lokacijama\n" +
            "• Predložiti zatvaranje na nepopularnim lokacijama\n" +
            "Popularne: veliki broj rezervacija i visoka zauzetost\n" +
            "Nepopularne: mali broj rezervacija i niska zauzetost\n" +
            "Sistem koristi podatke iz poslednjih 30 dana.";

        private string GetForumiIKomentariText() =>
            "Kada gost otvori forum za lokaciju na kojoj vlasnik ima smeštaj, vlasnik dobija obaveštenje.\n" +
            "Samo vlasnici smeštaja na toj lokaciji mogu ostavljati komentare.\n" +
            "Komentari vlasnika su posebno obeleženi.\n" +
            "Forum se označava kao koristan ako ima ≥ 10 komentara vlasnika i ≥ 20 komentara gostiju.";

        private string GetPrijaveKomentaraText() =>
            "Vlasnik može prijaviti komentar gosta ako taj gost nije bio na lokaciji (prema podacima iz sistema).\n" +
            "Broj prijava na svaki komentar je vidljiv svim korisnicima foruma.\n" +
            "To omogućava da se sumnjivi ili netačni komentari prepoznaju i ignorišu.";

        // Ostatak klase ostaje isti, sve postojeće event handler-e
        private void UserPanel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Otvorene korisničke opcije.");
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Visible;

            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -280,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                AccelerationRatio = 0.3
            };

            var transform = SidebarMenu.RenderTransform as TranslateTransform;
            transform?.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var helpView = new HelpView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(helpView);
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e) { }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e) { }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            window?.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            window?.NavigateTo(new GuestRatingView(_user, _hostWindow));
        }
    }
}
