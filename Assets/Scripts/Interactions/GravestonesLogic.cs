using System.Collections.Generic;
using UnityEngine;

// Buscamines de tombes: reparteixo les 3 maleïdes després d'obrir la primera i obro la porta quan el jugador neteja el tauler
public class GravestonesLogic : ActivatorBase
{
    // Tombes ordenades per files: tota la primera fila d'esquerra a dreta, després la segona, etc.
    public GravestoneController[] gravestones;

    // Quantes tombes hi ha a cada fila
    public int columns = 4;

    // Si està marcat, descarto els taulers que obligarien el jugador a endevinar
    public bool onlyLogicalBoards = true;

    // El que s'activa quan s'obre una maleïda (l'spawner d'enemics)
    public List<GameObject> TrapsToActivate = new List<GameObject>();

    // Segons que deixo veure la tomba vermella abans de tancar-les totes i tornar a començar
    public float resetDelay = 1.5f;

    // Sempre hi ha 3 maleïdes; la comprovació dels taulers està feta per a 3
    private int cursedCount = 3;

    private bool _boardGenerated = false;
    private int _safeOpened = 0;

    // Mentre espero per reiniciar no deixo obrir més tombes
    private bool _isResetting = false;

    void Start()
    {
        // Comprovo que el tauler està ben muntat a l'Inspector
        if (gravestones.Length % columns != 0)
        {
            Debug.LogError("[GravestonesLogic] " + gravestones.Length + " tombes no caben en files de " + columns + ".");
        }

        // Escolto quan el jugador vol obrir cada tomba
        foreach (var gravestone in gravestones)
        {
            gravestone.OnOpenRequested += HandleOpenRequest;
        }
    }

    // S'executa quan el jugador interactua amb qualsevol tomba del tauler
    private void HandleOpenRequest(GravestoneController gravestone)
    {
        // Si ja està resolt, estic reiniciant o la tomba ja estava oberta, no faig res
        if (_isActivated || _isResetting || gravestone.IsOpen)
        {
            return;
        }

        int index = System.Array.IndexOf(gravestones, gravestone);

        // La primera vegada reparteixo les maleïdes, així la primera tomba sempre és segura
        if (!_boardGenerated)
        {
            GenerateBoard(index);
            _boardGenerated = true;
        }

        if (gravestone.isCursed)
        {
            // He fallat: ensenyo la vermella, activo la trampa i d'aquí uns segons reinicio el tauler
            Debug.Log("[GravestonesLogic] Has obert la tomba " + index + " i era maleïda. Reinicio el tauler en " + resetDelay + " segons");
            gravestone.Open();
            ActivateTraps();
            _isResetting = true;
            Invoke(nameof(ResetBoard), resetDelay);
        }
        else
        {
            OpenSafe(index);
        }
    }

    // ---------- GENERAR EL TAULER ----------

    // Reparteixo les maleïdes a l'atzar sense tocar la primera tomba ni les seves veïnes
    private void GenerateBoard(int firstIndex)
    {
        // La primera i les seves veïnes no poden ser maleïdes, així el jugador comença amb una zona neta
        List<int> forbidden = GetNeighbours(firstIndex);
        forbidden.Add(firstIndex);

        List<int> candidates = new List<int>();
        for (int i = 0; i < gravestones.Length; i++)
        {
            if (!forbidden.Contains(i))
            {
                candidates.Add(i);
            }
        }

        if (candidates.Count < cursedCount)
        {
            Debug.LogError("[GravestonesLogic] El tauler és massa petit per a " + cursedCount + " maleïdes.");
            return;
        }

        // Provo taulers a l'atzar fins que en surti un que es pugui resoldre només amb lògica
        bool[] cursed = RandomCursed(candidates);
        int attempts = 1;
        for (int attempt = 0; attempt < 500; attempt++)
        {
            if (!onlyLogicalBoards || IsSolvable(cursed, firstIndex))
            {
                break;
            }
            cursed = RandomCursed(candidates);
            attempts++;
        }

        // Guardo a cada tomba si és maleïda i quantes maleïdes té al voltant (les espelmes que encendrà)
        int[] numbers = CountCursedNeighbours(cursed);
        string cursedList = "";
        for (int i = 0; i < gravestones.Length; i++)
        {
            gravestones[i].isCursed = cursed[i];
            gravestones[i].cursedNeighbours = numbers[i];

            if (cursed[i])
            {
                cursedList += i + " ";
            }
        }

        Debug.Log("[GravestonesLogic] Tauler generat en " + attempts + " intents. Maleïdes a les tombes: " + cursedList);
    }

    // Trio 3 tombes diferents a l'atzar entre les candidates
    private bool[] RandomCursed(List<int> candidates)
    {
        bool[] cursed = new bool[gravestones.Length];
        List<int> pool = new List<int>(candidates);

        for (int i = 0; i < cursedCount; i++)
        {
            int pick = Random.Range(0, pool.Count);
            cursed[pool[pick]] = true;
            pool.RemoveAt(pick);
        }
        return cursed;
    }

    // ---------- COMPROVAR QUE ES POT RESOLDRE SENSE ENDEVINAR ----------

    // Jugo la partida com un jugador perfecte: només obro tombes que segur que no són maleïdes
    private bool IsSolvable(bool[] cursed, int firstIndex)
    {
        int[] numbers = CountCursedNeighbours(cursed);
        bool[] open = new bool[gravestones.Length];
        OpenWithCascade(firstIndex, open, numbers);

        while (CountOpen(open) < gravestones.Length - cursedCount)
        {
            // Totes les maneres de posar 3 maleïdes que encaixen amb els números que veu el jugador
            List<bool[]> possibleBoards = GetPossibleBoards(open, numbers);

            // Si una tomba tancada no és maleïda en cap d'aquestes maneres, el jugador pot deduir que és segura
            bool foundSafe = false;
            for (int i = 0; i < gravestones.Length; i++)
            {
                if (!open[i] && IsSafeInAll(i, possibleBoards))
                {
                    OpenWithCascade(i, open, numbers);
                    foundSafe = true;
                }
            }

            // Si no hi ha cap tomba segura del tot, el jugador hauria d'endevinar
            if (!foundSafe)
            {
                return false;
            }
        }
        return true;
    }

    // Provo totes les combinacions de 3 tombes tancades i em quedo amb les que donen els números visibles
    private List<bool[]> GetPossibleBoards(bool[] open, int[] numbers)
    {
        List<int> closed = new List<int>();
        for (int i = 0; i < gravestones.Length; i++)
        {
            if (!open[i])
            {
                closed.Add(i);
            }
        }

        List<bool[]> boards = new List<bool[]>();
        for (int a = 0; a < closed.Count; a++)
        {
            for (int b = a + 1; b < closed.Count; b++)
            {
                for (int c = b + 1; c < closed.Count; c++)
                {
                    bool[] board = new bool[gravestones.Length];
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
        int[] boardNumbers = CountCursedNeighbours(board);
        for (int i = 0; i < gravestones.Length; i++)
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
        foreach (var board in boards)
        {
            if (board[index])
            {
                return false;
            }
        }
        return true;
    }

    // ---------- OBRIR I TANCAR TOMBES ----------

    // Obro una tomba segura; sense cascada, perquè sigui el jugador qui obri les veïnes
    private void OpenSafe(int index)
    {
        gravestones[index].Open();
        _safeOpened++;
        Debug.Log("[GravestonesLogic] Tomba " + index + " segura, té " + gravestones[index].cursedNeighbours + " maleïdes al voltant. Portes " + _safeOpened + " de " + (gravestones.Length - cursedCount));

        // Si ja estan obertes totes les segures sense haver fallat, el puzle està resolt i obro la porta
        if (_safeOpened == gravestones.Length - cursedCount)
        {
            Debug.Log("[GravestonesLogic] Puzle completat, obro la porta");
            ActivateObjects(true);
        }
    }

    // Tanco totes les tombes i deixo el tauler a punt per a una partida nova
    private void ResetBoard()
    {
        foreach (var gravestone in gravestones)
        {
            gravestone.Close();
        }

        // La pròxima tomba que s'obri tornarà a repartir les maleïdes, així que també serà segura
        _boardGenerated = false;
        _safeOpened = 0;
        _isResetting = false;
        Debug.Log("[GravestonesLogic] Tauler reiniciat, pots tornar a jugar");
    }

    // Simulo la partida a IsSolvable: si una tomba té 0, el jugador sap que les seves veïnes són segures i les obre
    private void OpenWithCascade(int startIndex, bool[] open, int[] numbers)
    {
        List<int> pending = new List<int>();
        pending.Add(startIndex);

        while (pending.Count > 0)
        {
            int index = pending[pending.Count - 1];
            pending.RemoveAt(pending.Count - 1);

            if (open[index])
            {
                continue;
            }

            open[index] = true;

            if (numbers[index] == 0)
            {
                pending.AddRange(GetNeighbours(index));
            }
        }
    }

    // Activo l'spawner (o el que hi hagi a la llista) igual que les trampes de PlatesLogic
    private void ActivateTraps()
    {
        foreach (var trap in TrapsToActivate)
        {
            if (trap == null)
            {
                continue;
            }

            IActivable activable = trap.GetComponent<IActivable>();
            if (activable != null)
            {
                activable.Activate(true);
            }
        }
    }

    // ---------- AJUDES ----------

    // Retorno les posicions de les tombes que envolten una tomba, diagonals incloses
    private List<int> GetNeighbours(int index)
    {
        int rows = gravestones.Length / columns;
        int row = index / columns;
        int col = index % columns;
        List<int> neighbours = new List<int>();

        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                bool isSelf = r == row && c == col;
                bool isInside = r >= 0 && r < rows && c >= 0 && c < columns;
                if (!isSelf && isInside)
                {
                    neighbours.Add(r * columns + c);
                }
            }
        }
        return neighbours;
    }

    // Per a cada tomba compto quantes maleïdes té al voltant
    private int[] CountCursedNeighbours(bool[] cursed)
    {
        int[] numbers = new int[gravestones.Length];
        for (int i = 0; i < gravestones.Length; i++)
        {
            foreach (int n in GetNeighbours(i))
            {
                if (cursed[n])
                {
                    numbers[i]++;
                }
            }
        }
        return numbers;
    }

    // Compto quantes tombes estan obertes a la simulació
    private int CountOpen(bool[] open)
    {
        int count = 0;
        foreach (bool isOpen in open)
        {
            if (isOpen)
            {
                count++;
            }
        }
        return count;
    }
}