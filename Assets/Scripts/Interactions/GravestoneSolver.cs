using System.Collections.Generic;
using UnityEngine;

public class GravestonesSolver : MonoBehaviour
{
    private GravestonesBoard _board;

    void Awake()
    {
        _board = GetComponent<GravestonesBoard>();
    }

    // Començo amb la primera tomba oberta i, a cada volta, obro totes les que el jugador podria deduir que són segures
    public bool IsSolvable(bool[] cursed, int firstIndex)
    {
        //Calculo les veïnes maleïdes
        int[] numbers = _board.CountCursedNeighbours(cursed);
        bool[] open = new bool[cursed.Length];
        //Primera tomba oberta
        open[firstIndex] = true;

        //Tombes obertes
        int openCount = 1;
        //Segures que ha d'obrir per guanyar
        int safeCount = cursed.Length - 3;

        //Mentre no estiguin totes obertes es segueix jugant
        while (openCount < safeCount)
        {

            // Totes les maneres de posar 3 maleïdes que encaixen amb el que veu el jugador
            List<bool[]> possibleBoards = GetPossibleBoards(open, numbers);

            // Una tomba tancada que no és maleïda en cap d'aquestes maneres és segura segur
            bool foundSafe = false;

            //Recorro totes les tombes 
            for (int i = 0; i < cursed.Length; i++)
            {
                //Si està tancada i no es maleïda en cap de les combinacions possibles, la puc obrir i és segura
                if (!open[i] && IsSafeInAll(i, possibleBoards))
                {
                    open[i] = true; //Obert
                    openCount++; //Sumo 1 a les obertes
                    foundSafe = true; //Apunto que he trobat una segura
                }
            }

            // Si no n'hi ha cap de segura
            if (!foundSafe)
            {
                return false;
            }
        }
        return true;
    }

    // Provo totes les combinacions de 3 tombes tancades i em quedo amb les que donen els mateixos números
    private List<bool[]> GetPossibleBoards(bool[] open, int[] numbers)
    {
        List<int> closed = new List<int>();
        for (int i = 0; i < open.Length; i++)
        {
            //Si la tomba està tancada, l'afegeixo a la llista de tancades
            if (!open[i])
            {
                closed.Add(i);
            }
        }

        //Llista de combinacions possibles
        List<bool[]> boards = new List<bool[]>();
        for (int a = 0; a < closed.Count; a++)
        {
            for (int b = a + 1; b < closed.Count; b++)
            {
                for (int c = b + 1; c < closed.Count; c++)
                {
                    bool[] board = new bool[open.Length];
                    board[closed[a]] = true;
                    board[closed[b]] = true;
                    board[closed[c]] = true;

                    if (MatchesNumbers(board, open, numbers))
                    {
                        boards.Add(board);
                    }
                }
            }
        }
        return boards;
    }

    // Una combinació encaixa si cada tomba oberta veu el mateix nombre de maleïdes que al tauler real
    private bool MatchesNumbers(bool[] board, bool[] open, int[] numbers)
    {
        int[] boardNumbers = _board.CountCursedNeighbours(board);
        for (int i = 0; i < open.Length; i++)
        {
            if (open[i] && boardNumbers[i] != numbers[i])
            {
                return false;
            }
        }
        return true;
    }

    // Miro si una tomba és segura en totes les combinacions possibles
    private bool IsSafeInAll(int index, List<bool[]> boards)
    {
        //Recorro totes les combinacions possibles
        foreach (var board in boards)
        {
            if (board[index])
            {
                return false;
            }
        }
        return true;
    }
}
