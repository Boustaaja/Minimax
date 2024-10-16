namespace Connect4Minimax;

public class Computer
{
    /// <summary>
    /// Menetelmä tietyn pelaajan pelikentän nykyisen tilan arvioimiseksi
    /// Palauttaa arvion pelimerkkien sijainnista laudalla
    /// </summary>
    public int EvaluateBoard(BoardCell player, BoardCell[,] gameBoard)
    {
        int score = 0;

        // arvioi kaikki vaakaviivat
        for (int row = 0; row < gameBoard.GetLength(0); row++)
        {
            for (int col = 0; col < 4; col++)
            {
                score += EvaluateLine(player, gameBoard, row, col, 0, 1);
            }
        }

        // kaikkien pystysuorien viivojen arviointi
        for (int col = 0; col < gameBoard.GetLength(1); col++)
        {
            for (int row = 0; row < 3; row++)
            {
                score += EvaluateLine(player, gameBoard, row, col, 1, 0);
            }
        }

        //avioi diagonaaalisia viivoja vasemmalta oikealle
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                score += EvaluateLine(player, gameBoard, row, col, 1, 1);
            }
        }

        // arvioi kaikki digonaaliset viivat oikealta vasemmalle
        for (int row = 0; row < 3; row++)
        {
            for (int col = 3; col < 7; col++)
            {
                score += EvaluateLine(player, gameBoard, row, col, 1, -1);
            }
        }

        return score;
    }

    // <summary>
    // arvioi neljän solun rivin (pysty, vaaka tai diagonaalinen)
    //</summary>
    private int EvaluateLine(BoardCell player, BoardCell[,] gameBoard, int row, int col, int deltaRow, int deltaCol)
    {
        int playerCount = 0, computerCount = 0, emptyCount = 0;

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
                computerCount++;
            }
            else
            {
                emptyCount++; //jos solu on tyhjä, lisää tyhjän laskurin määrää
            }
        }

        // jos vastustajalla on kolme peräkkäistä pelinappulaa ja yksi tyhjä paikka, täytyy estää se
        if (computerCount == 3 && emptyCount == 1) 
        {
            return -200; //kriittinen uhka
        }
        // pelaajan rivi, jossa on 3 nappulaa ja 1 tyhjä paikka, on loistava yhdistelmä voittoon
        if (playerCount == 3 && emptyCount == 1)
        {
            return 100; //  voiton prioriteetti
        }
        //pelaajan rivi, jossa on 2 nappulaa ja 2 tyhjää paikkaa, on mahdollinen yhdistelmä
        else if (computerCount == 2 && emptyCount == 2)
        {
            return 5; 
        }
        //vastustajan estäminen, jos hänellä on 2 nappulaa peräkkäin
        if (playerCount == 2 && emptyCount == 2)
        {
            return -5; //   yritys estää vastustajan yhdistelmä
        }
        // rivi ei muodosta uhkaa tai hyötyä
        return 0;
    }

    /// <summary>
    /// Minimax-algoritmi Alpha-Beta-karsinnalla.
    /// Määrittää parhaan mahdollisen siirron tietokoneelle.
    /// </summary>
    /// <param name = "isMaximizing">Lippu, joka osoittaa, kumman vuoro on. True — tietokoneen vuoro (maksimointi), false — pelaajan vuoro (minimointi)</param>
    /// <param name="alpha">Paras arvo, jonka maksimoiva osapuoli voi taata nykyisellä tasolla tai korkeammalla.</param>
    ///<param name="beta">Paras arvo, jonka minimoiva osapuoli voi taata nykyisellä tasolla tai korkeammalla.</param>

    public (int score, int column) MinimaxAndAlphaBeta(Board board, int depth, bool isMaximizing, int alpha, int beta)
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
            return (EvaluateBoard(BoardCell.Computer, board.GetBoard()), -1);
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
                Board newBoard = board.Clone();
                newBoard.UpdateBoard(column, BoardCell.Computer);

                //kutsutaan rekursiivisesti Minimax seuraavalle siirrolle (pelaajan siirto)
                int score = MinimaxAndAlphaBeta(newBoard, depth - 1, false, alpha, beta).score;
                /// jos nykyinen siirto antaa paremman tuloksen, päivitetään paras tulos ja sarake
                if (score > bestScore)
                {
                    bestScore = score;
                    bestColumn = column;
                }

                // päivitä Alpha
                alpha = Math.Max(alpha, score);
                if (alpha >= beta)
                {
                    break;
                }
            }
        }

        else // Jos se on pelaajan siirto
        {
            bestScore = int.MaxValue; //alustetaan minimiarvo mahdollisimman suureksi.
            foreach (int column in freeColumns)
            {
                Board newBoard = board.Clone();
                newBoard.UpdateBoard(column, BoardCell.Player);

                // //kutsutaan rekursiivisesti Minimax seuraavalle siirrolle (tietokoneen  siirto)
                int score = MinimaxAndAlphaBeta(newBoard, depth - 1, true, alpha, beta).score;
                if (score < bestScore) //js nykyinen siirto antaa huonoimman tuloksen tietokoneelle, päivitetään minimiarvo
                {
                    bestScore = score;
                    bestColumn = column;
                }

                //päivitä Beta
                beta = Math.Min(beta, score);
                if (alpha >= beta)
                {
                    break;
                }
            }
        }

        return (bestScore, bestColumn);
    }

    /// <summary>
    /// Haetaan tekoälyn siirto ja palautetaan se käyttöliittymälle
    /// </summary>
    /// <param name="gameBoard"></param>
    /// <returns></returns>
    public async Task<int> GetAiMove(Board gameBoard)
    {
        var freeColumns = gameBoard.GetFreeColumns();
        if (freeColumns.Count > 0)
        {
            //Minimax valitaksesi parhaan tekoälyliikkeen
            var (score, bestColumn) = MinimaxAndAlphaBeta(gameBoard, 5, true, int.MinValue, int.MaxValue);
            return bestColumn;
        }
        return -1;
    }
}
