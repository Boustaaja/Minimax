using System.Data.Common;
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
    private Board gameBoard = new Board();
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
            await AiMove();
        }
    }

    /// <summary>
    /// Tarkistetaan onko kyseinen ruutu vapaana Board-luokan avulla.
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    private bool IsCellTaken(int row, int column)
    {
        BoardCell[,] boardState = gameBoard.GetBoard();

        if (boardState[row, column] != BoardCell.Empty)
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
        // Haetaan pelilaudan tila
        BoardCell[,] boardState = gameBoard.GetBoard();
        // Jos alapuolinen ruutu on tyhjä, palautetaan true, muuten false
        if (boardState[row + 1, column] == BoardCell.Empty)
        {
            return true;
        }
        else
        {
            return false;
        }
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
            int playerColumn = Grid.GetColumn(ellipse);

            if (!IsCellTaken(row, playerColumn) && !IsBelowCellEmpty(row, playerColumn))
            {
                // Päivitetään ihmispelaajan merkki pelilaudalle(enum), jos mahdollista
                var gameState = gameBoard.UpdateBoard(playerColumn, BoardCell.Player);
                // Päivitetään myös käyttöliittymään pelimerkki
                UpdateUIforMove(playerColumn, BoardCell.Player);

                // Tarkistetaan tässä vaiheessa pelitilanne
                if (gameState == GameState.PlayerWin)
                {
                    TBInfo.Text = "Voitit pelin!";
                    return;
                }
                else if (gameState == GameState.Draw)
                {
                    TBInfo.Text = "Tasapeli!";
                    return;
                }

                // Vaihdetaan vuoro tekoälylle
                yourTurn = false;
                TBInfo.Text = "";
                TBTurn.Foreground = Brushes.Yellow;
                TBTurn.Text = aiText;
                await AiMove(); // Huomioidaan asynkroninen kutsu
            }
            // Annetaan ilmoitus jos siirto ei ole sallittu
            else
            {
                TBInfo.Text = "Valitse kelvollinen ruutu!";
            }
        }
    }
    /// <summary>
    /// Hankitaan tekoälyn siirto
    /// </summary>
    /// <returns></returns>
    private async Task AiMove()
    {
        // Määritetään pieni viive(1 sek.) tekoälyn ja ihmispelaajan siirtojen välille. Näyttää paremmalta/selkeämmältä kun vuoro vaihtuu
        await Task.Delay(1000);

        // Tarkistetaan onko pelilauta täynnä. Jos vapaita paikkoja on jäljellä -->
        var freeColumns = gameBoard.GetFreeColumns();
        if (freeColumns.Count > 0)
        {
            // Tarkistetaan seuraavaksi onko pelilauta tyhjä, eli nyt kyseessä olisi tekoälyn avaus-siirto
            if (gameBoard.IsBoardEmpty())
            {
                // Päätetään että avaus-siirto tehdään randomisti, jotta pelissä pysyy hieman satunnaisuutta
                int aiColumn = freeColumns[rnd.Next(freeColumns.Count)];

                // Asetetaan tekoälyn merkki pelilaudalle(enum)
                var gameState = gameBoard.UpdateBoard(aiColumn, BoardCell.Computer);

                UpdateUIforMove(aiColumn, BoardCell.Computer);

                // Tarkistetaan tässä vaiheessa pelitilanne
                if (gameState == GameState.ComputerWin)
                {
                    TBInfo.Text = "Hävisit!";
                    return;
                }
                else if (gameState == GameState.Draw)
                {
                    TBInfo.Text = "Tasapeli!";
                    return;
                }
            }
            else
            {
                // Tästä puuttuu vielä koodi
                // Jos kyseessä ei ole pelin avaussiirto.
                // Haetaan minimax-algoritmin avulla tekoälyn paras mahdollinen siirto. Ja tehdään siirto sen mukaan
            }

            // Palautetaan vuoro ihmispelaajalle
            yourTurn = true;
            TBTurn.Foreground = Brushes.Coral;
            TBTurn.Text = youText;
            TBInfo.Text = yourInfo;
        }
    }
    /// <summary>
    /// Päivitetään käyttöliittymään vuorossa olleen pelaajan pelimerkki, vuoron aikana pelattuun ruutuun
    /// </summary>
    /// <param name="column"></param>
    /// <param name="player"></param>
    private void UpdateUIforMove(int column, BoardCell player)
    {
        foreach (var child in Gameboard.Children)
        {
            if (child is Ellipse elli && Grid.GetColumn(elli) == column)
            {
                {
                    int row = Grid.GetRow(elli);
                    // Tarkistetaan, onko pelilaudalla kyseisen rivin ja sarakkeen kenttä vuorossa olevan pelaajan kenttä
                    BoardCell currentCell = gameBoard.GetBoard()[row, column];

                    if (currentCell == player)
                    {
                        // Jos kyseessä on tietokonepelaaja, käytetään keltaista väriä
                        if (player == BoardCell.Computer)
                        {
                            elli.Fill = Brushes.Yellow; // Asetetaan väri
                        }
                        // Muussa tapauksessa, pelaaja on ihminen
                        else
                        {
                            elli.Fill = Brushes.Coral; // Asetetaan väri
                        }

                        break;
                    }
                }
            }
        }
    }
}
