using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Connect4Minimax;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    // Pelilauta taulukkoon tallennetaan pelin logiikka, eli missä kohtaa pelilautaa on pelimerkki
    // Ihmispelaaja.Väri = Coral
    // AI.Väri = Yellow
    private string[,] gameboard = new string[6, 7];
    private string youText = "SINUN VUOROSI";
    private string aiText = "TEKOÄLYN VUORO";
    private string yourInfo = "Aseta pelimerkkisi pelilaudalle";
    private bool yourTurn = true;
    Random rnd = new Random();

    public MainWindow()
    {
        InitializeComponent();
        NewGame.Visibility = Visibility.Collapsed;
        StartGame();
    }

    /// <summary>
    /// Aloitetaan peli arpomalla aloittaja
    /// </summary>
    private async void StartGame()
    {
        //Valitaan randomilla 0 tai 1
        var order = rnd.Next(2);

        if (order == 0) // Jos satunnaisluku on 0 = ihmis-pelaaja aloittaa
        {
            TBTurn.Text = youText;
            TBTurn.Foreground = Brushes.Coral;
            TBInfo.Text = yourInfo;
            yourTurn = true;
        }
        else // muutoin tekoäly aloittaa
        {
            TBInfo.Text = "";
            TBTurn.Text = aiText;
            TBTurn.Foreground = Brushes.Yellow;
            yourTurn = false;
        }
    }

    /// <summary>
    /// Tarkistetaan onko kyseinen ruutu vapaana
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    private bool IsCellTaken(int row, int column)
    {
        // Tarkistetaan onko peliruudussa pelimerkki
        if (gameboard[row, column] != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private void NewGame_clicked(object sender, RoutedEventArgs e)
    {
        // Tyhjennetään pelilauta ja aloitetaan uusi peli
    }

    /// <summary>
    /// Kun kursori saapuu ruutuun, tarkistetaan onko ruutu varattu, ja värjätään ruudukon ellipsi pelaajan värillä(Coral) jos se on vapaana.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Ellipse_MouseEnter(object sender, MouseEventArgs e)
    {
        if (!yourTurn) return;

        if (sender is Ellipse ellipse)
        {
            int row = Grid.GetRow(ellipse);
            int column = Grid.GetColumn(ellipse);

            if (IsBelowCellEmpty(row, column) == false && IsCellTaken(row, column) == false)
            {
                // Värjätään sallitun ruudun ellipse tilapäisesti pelaajan värillä
                ellipse.Fill = Brushes.Coral;
            }
        }
    }

    /// <summary>
    /// Tarkistaa, onko alla oleva ruutu vapaana.
    /// </summary>
    private bool IsBelowCellEmpty(int row, int column)
    {
        // Jos ollaan alimmalla rivillä, ei ole alapuolista ruutua, joten tänne voitaisiin sijoittaa pelimerkki
        if (row == 5)
        {
            return false;
        }
        // Jos alapuolinen ruutu on tyhjä, palautetaan true
        return !IsCellTaken(row + 1, column);
    }
    /// <summary>
    /// Palauttaa ellipsin värin takaisin oletusarvoiseksi(musta)
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Ellipse_MouseLeave(object sender, MouseEventArgs e)
    {
        if (sender is Ellipse ellipse)
        {
            // Palautetaan ellipsin väri poistuttaessa ruudusta.
            // Jos kursori käy ruudussa joka on jo varattu, tämän väriä ei palauteta mustaksi, joten varmistetaan että ruutu on tyhjä.
            if (!IsCellTaken(Grid.GetRow(ellipse), Grid.GetColumn(ellipse)))
            {
                ellipse.Fill = Brushes.Black;
            }
        }
    }

    /// <summary>
    /// Kun ellipsiä painetaan, asetetaan pelaajan pelimerkki ruutuun jos mahdollista. Jos on tekoälyn vuoro, klikkausta ei huomioida.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void Ellipse_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!yourTurn) return;

        if (sender is Ellipse ellipse)
        {
            int row = Grid.GetRow(ellipse);
            int column = Grid.GetColumn(ellipse);

            if (!IsCellTaken(row, column) && !IsBelowCellEmpty(row, column))
            {
                AddPlayerMove(row, column);
                ellipse.Fill = Brushes.Coral;

                // Vaihda vuoro tekoälylle
                yourTurn = false;
                TBInfo.Text = "";
                TBTurn.Foreground = Brushes.Yellow;
                TBTurn.Text = aiText;
                await AiMove(); // Huomioidaan asynkroninen kutsu
            }

            else
            {
                TBInfo.Text = "Valitse kelvollinen ruutu!";
            }
        }
    }
    /// <summary>
    /// Talletetaan pelaajan siirto pelilauta-taulukkoon. Kuvataan ihmispelaaja kirjaimella "H"
    /// </summary>
    /// <param name="row"></param>
    /// <param name="column"></param>
    private void AddPlayerMove(int row, int column)
    {
        gameboard[row, column] = "H"; // H=human
    }
    /// <summary>
    /// Hankitaan tekoälyn siirto
    /// </summary>
    /// <returns></returns>
    private async Task AiMove()
    {
        // Määritetään pieni viive(1 sek.) tekoälyn ja ihmispelaajan siirtojen välille. Näyttää paremmalta/selkeämmältä kun vuoro vaihtuu
        await Task.Delay(1000);

        // Haetaan minimax-algoritmin avulla tekoälyn paras siirto
        // Lisätään muut toiminnot ja palautetaan vuoro pelaajalle.
    }
}
