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
                score = EvaluateLine(player, gameBoard, row, col, 1, 1);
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
                Board newBoard = board.Clone();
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
