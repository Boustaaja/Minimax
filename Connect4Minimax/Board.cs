using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Security.Cryptography.Pkcs;
using System.Windows.Input;
using System.Windows.Media;

namespace Connect4Minimax;

public enum BoardCell {
    Empty = 0, // Default
    Player = 1,
    Computer = 2,
}

public enum GameState {
    Continue = 0, // Defualt, peli vielä käynnissä
    PlayerWin = 1, // Pelaaja voitti
    ComputerWin = 2, // Tietokone voitti
    Draw = 3, // Tasapeli
    InvalidMove = 4, // Huono siirto
}


// Pelilautaluokka
public class Board
{
    private BoardCell[,] gameBoard = new BoardCell[6, 7];

    /// <summary>
    /// Pelilaudan getteri
    /// </summary>
    public BoardCell[,] GetBoard()
    {
        return gameBoard;
    }

    /// <summary>
    /// Pelilaudan päivitys
    /// Palauttaa tämänhetkisen pelitilanteen (voitto, tasapeli, peli jatkuu)
    /// </summary>
    public GameState UpdateBoard(int column, BoardCell player)
    {
        // Käydään sarake läpi alhaalta ylöspäin
        for (int i = gameBoard.GetLength(0) - 1; i >= 0; i--)
        {
            // Katotaan tyhjät paikat
            if (gameBoard[i, column] == BoardCell.Empty)
            {
                // Paikka löyty
                gameBoard[i, column] = player;
                return GetGameState(player);
            }
        }
        // Sarake on täynnä
        return GameState.InvalidMove;
    }

    /// <summary>
    /// Tarkistetaan vapaat sarakkeet ja palautetaan indeksit
    /// Jos palauttaa tyhjän listan, lauta on täynnä ja peli pelattu
    /// </summary>
    public List<int> GetFreeColumns()
    {
        List<int> freeColumns = new List<int>();

        // Luupataan ylimmän rivin kaikki sarakkeet, katotaan onko tyhjät vai ei
        for (int i = 0; i < gameBoard.GetLength(1); i++)
        {
            if (gameBoard[0, i] == BoardCell.Empty)
            {
                freeColumns.Add(i);
            }
        }

        return freeColumns;
    }

    /// <summary>
    /// Tarkistetaan onko pelilauta täysin tyhjä
    /// </summary>
    /// <returns>True, jos lauta on tyhjä, muutoin false</returns>
    public bool IsBoardEmpty()
    {
        for (int row = 0; row < gameBoard.GetLength(0); row++)
        {
            for (int column = 0; column < gameBoard.GetLength(1); column++)
            {
                if (gameBoard[row, column] != BoardCell.Empty)
                {
                    return false; // Löydetty pelimerkki, lauta ei ole tyhjä
                }
            }
        }
        return true; // Kaikki solut ovat tyhjiä
    }

    /// <summary>
    /// Tarkistetaan voittaja
    /// </summary>
    private GameState GetGameState(BoardCell player)
    {
        // Tarkista vaakasuorat, pystysuorat ja vinot voitot
        for (int row = 0; row < gameBoard.GetLength(0); row++)
        {
            for (int col = 0; col < gameBoard.GetLength(1); col++)
            {
                if (CheckDirection(row, col, 1, 0, player) ||  // vaakasuora
                    CheckDirection(row, col, 0, 1, player) ||  // pystysuora
                    CheckDirection(row, col, 1, 1, player) ||  // diagonaalinen /
                    CheckDirection(row, col, 1, -1, player))    // diagonaalinen \
                {
                    return (GameState)player;
                }
            }
        }

        // Onko tasapeli
        if (!GetFreeColumns().Any())
        {
            return GameState.Draw;
        }
        // Peli jatkuu normaalisti
        return GameState.Continue;
    }

    // Tarkista suunta
    private bool CheckDirection(int row, int col, int deltaRow, int deltaCol, BoardCell player)
    {
        for (int i = 0; i < 4; i++)
        {
            int r = row + i * deltaRow;
            int c = col + i * deltaCol;
            if (r < 0 || r >= gameBoard.GetLength(0) || c < 0 || c >= gameBoard.GetLength(1) || gameBoard[r, c] != player)
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Menetelmä tietyn pelaajan pelikentän nykyisen tilan arvioimiseksi
    /// Palauttaa arvion pelimerkkien sijainnista laudalla
    /// </summary>
    public int EvaluateBoard(BoardCell player)
    {
        int score = 0;

        // arvioi kaikki vaakaviivat
        for (int row = 0; row < gameBoard.GetLength(0); row++)
        {
            for (int col = 0; col < 4; col++)
            {
                score += EvaluateLine(player, row, col, 0, 1);
            }
        }

        // kaikkien pystysuorien viivojen arviointi
        for (int col = 0; col < gameBoard.GetLength(1); col++)
        {
            for (int row = 0; row < 3; row++)
            {
                score += EvaluateLine(player, row, col, 1, 0);
            }
        }

        //avioi diagonaaalisia viivoja vasemmalta oikealle
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                score = EvaluateLine(player, row, col, 1, 1);
            }
        }

        // arvioi kaikki digonaaliset viivat oikealta vasemmalle
        for (int row = 0; row < 3; row++)
        {
            for (int col = 3; col < 7; col++)
            {
                score += EvaluateLine(player, row, col, 1, -1);
            }
        }

        return score;
    }

    // <summary>
    // arvioi neljän solun rivin (pysty, vaaka tai diagonaalinen)
    //</summary>
    private int EvaluateLine(BoardCell player, int row, int col, int deltaRow, int deltaCol)
    {
        int score = 0;
        int playerCount = 0, opponentCount = 0, emptyCount = 0;

        for (int i = 0; i < 4; i++)
        {
            BoardCell cell = gameBoard[row + i * deltaRow, col + i * deltaCol];

            //jos solu kuuluu pelaajalle, lisää pelaajalaskuria
            if (cell == player)
            {
                playerCount++;
            }
            // ojs se kuuluu vastustajalle, lisäämme vastustajan laskuria
            else if (cell == (player == BoardCell.Computer ? BoardCell.Player : BoardCell.Computer))
            {
                opponentCount++;
            }
            else
            {
                emptyCount++; //jos solu on tyhjä, lisää tyhjän laskurin määrää
            }

            if (playerCount == 4) // jos 4 pelaajan pelimerkkiä on peräkkäin, tämä on voittolinja
            {
                score += 100;
            }
            else if (playerCount == 3 && emptyCount == 1) //3 pelimerkkiä ja 1 tyhjä tila - vahva yhdistelmä
            {
                score += 10;
            }
            else if (playerCount == 2 && emptyCount == 2) // 2 pelimerkkiä ja 2 tyhjää tilaa - heikko, mutta lupaava yhdistelmä
            {
                score += 5;
            }

            if (opponentCount == 3 && emptyCount == 1) //jkos vastustajalla on 3 pelimerkkiä ja 1 tyhjä, tämä on uhka - vähennämme pisteitä
            {
                score -= 10;
            }
        }

        return score;
    }

    /// <summary>
    /// Kloonaa pelilaudan simuloidakseen tulevia liikkeitä
    /// </summary>
    public Board CloneBoard()
    {
        Board newBoard = new Board();
        for (int row = 0; row < gameBoard.GetLength(0); row++) //silmukka kaikille laudan riveille.
        {
            for (int col = 0; col < gameBoard.GetLength(1); col++) // silmukka kaikille sarakkeille jokaisessa laudan rivissä.
            {
                newBoard.GetBoard()[row, col] = gameBoard[row, col];
            }
        }

        return newBoard;
    }


    /// <summary>
    /// Minimax-algoritmi optimaalisen siirron etsimiseksi.
    /// Määrittää parhaan mahdollisen siirron tietokoneelle.
    /// </summary>
    /// <param name = "isMaximizing">Lippu, joka osoittaa, kumman vuoro on. True — tietokoneen vuoro (maksimointi), false — pelaajan vuoro (minimointi)</param>
    public (int score, int column) Minimax(Board board, int depth, bool isMaximizing)
    {
        // pelin nykyinen tila tietokoneelle
        GameState state = board.GetGameState(BoardCell.Computer);

        //jos tietokone voittaa, palauta korkein pistemäärä ja -1 siirrosta
        if (state == GameState.ComputerWin)
        {
            return (1000, -1);
        }

        // Jos pelaaja voittaa, palauta alhainen pistemäärä ja -1 siirrosta
        if (state == GameState.PlayerWin)
        {
            return (-1000, -1);
        }

        //jos on tasapeli tai hakusyvyys saavuttaa 0, palauta laudan pisteet
        if (state == GameState.Draw || depth == 0)
        {
            return (board.EvaluateBoard(BoardCell.Computer), -1);
        }

        List<int> freeColumns = board.GetFreeColumns(); //luettelo ilmaisista sarakkeista
        if (freeColumns.Count == 0) //jos vapaita sarakkeita ei ole, palautetaan - tasapeli.
        {
            return (0, -1);
        }

        //  muuttujan alustaminen laskennan parantamiseksi
        int bestScore;
        int bestColumn = -1;

        if (isMaximizing) //js se on tietokoneen liike
        {
            bestScore = int.MinValue; // alustetaan maksimiarvo mahdollisimman pieneksi
            foreach (int column in freeColumns) //käy läpi ilmaiset sarakkeet
            {
                Board newBoard = board.CloneBoard();
                newBoard.UpdateBoard(column, BoardCell.Computer);

                //kutsutaan rekursiivisesti Minimax seuraavalle siirrolle (pelaajan siirto)
                int score = Minimax(newBoard, depth - 1, false).score;
                /// jos nykyinen siirto antaa paremman tuloksen, päivitetään paras tulos ja sarake
                if (score > bestScore)
                {
                    bestScore = score;
                    bestColumn = column;
                }
            }
        }

        else // Jos se on pelaajan siirto
        {
            bestScore = int.MaxValue; //alustetaan minimiarvo mahdollisimman suureksi.
            foreach (int column in freeColumns)
            {
                Board newBoard = board.CloneBoard();
                newBoard.UpdateBoard(column, BoardCell.Player);

                // //kutsutaan rekursiivisesti Minimax seuraavalle siirrolle (tietokoneen  siirto)
                int score = Minimax(newBoard, depth - 1, true).score;
                if (score < bestScore) //js nykyinen siirto antaa huonoimman tuloksen tietokoneelle, päivitetään minimiarvo
                {
                    bestScore = score;
                    bestColumn = column;
                }
            }
        }

        return (bestScore, bestColumn);
    }

}
