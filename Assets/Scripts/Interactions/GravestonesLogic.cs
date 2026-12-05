using System.Collections.Generic;
using UnityEngine;


public class GravestonesLogic : ActivatorBase
{

    public GravestoneController[] gravestones; //Tombes


    public int columns = 4; //Columnes de tombes


    public GhostSpawner ghostSpawner; //Trampa: els fantasmes que surten al fallar


    public float resetDelay = 1.5f; //Temps de reinici després de matar els fantasmes


    private int cursedCount = 3; //Tombes maleïdes

    private GravestonesBoard _board;

    private GravestonesSolver _solver;

    private bool _boardGenerated = false; //Estat principal abans de pulsar una tomba
    private int _safeOpened = 0; //Número de tombes segures obertes

    private bool _isResetting = false; //Bloqueig de les tombes deprés de fallar, fins que morin els fantasmes

    void Awake()
    {
        _board = GetComponent<GravestonesBoard>();
        _solver = GetComponent<GravestonesSolver>();
        _board.Setup(gravestones.Length, columns); //Cuantas tombes i columnes
    }

    void Start()
    {
        // Escolto quan el jugador vol obrir cada tomba
        foreach (var gravestone in gravestones)
        {
            gravestone.OnOpenRequested += HandleOpenRequest; //Interactuable
        }

        // Escolto quan el jugador ha matat tots els fantasmes de la trampa
        if (ghostSpawner != null)
        {
            ghostSpawner.OnAllGhostsDead += OnGhostsDefeated;
        }
    }


    private void HandleOpenRequest(GravestoneController gravestone)
    {

        if (_isActivated || _isResetting || gravestone.IsOpen)
        {
            return; // Si ja està resolt, hi ha fantasmes vius o la tomba ja estava oberta, no faig res
        }

        int index = System.Array.IndexOf(gravestones, gravestone); //On és la tumba, posició de l'array


        if (!_boardGenerated)
        {
            //Si no s'ha generat el board, al clicar la primera tomba es genera i per tant la primera mai serà incorrecte
            GenerateBoard(index);
            _boardGenerated = true; //Ja estan repartides
        }

        if (gravestone.isCursed)
        {
            // Si la tomba clicada es dolenta, es pinta de vermell, bloquejo el tauler i surten els fantasmes
            Debug.Log("[GravestonesLogic] La tomba " + index + " era maleïda. Mata els fantasmes per tornar a jugar");
            gravestone.Open();
            _isResetting = true;
            LockBoard();

            if (ghostSpawner != null)
            {
                // El tauler es reiniciarà quan morin tots (OnGhostsDefeated)
                ghostSpawner.SpawnGhosts();
            }
            else
            {
                // Si no hi ha trampa posada, reinicio com abans perquè el puzle no es quedi bloquejat
                Invoke(nameof(ResetBoard), resetDelay);
            }
        }
        else
        {
            //Si no es maleïda és segura
            OpenSafe(index);
        }
    }


    private void GenerateBoard(int firstIndex)
    {
        //Reparteixo les tombes al atzar (array de 16 y 3 maleïdes)
        bool[] cursed = _board.RandomCursed(firstIndex, cursedCount);
        for (int attempt = 0; attempt < 500; attempt++)
        {
            if (_solver == null || _solver.IsSolvable(cursed, firstIndex))
            {
                break;
            }
            cursed = _board.RandomCursed(firstIndex, cursedCount);
        }

        // Guardo a cada tomba quantes maleïdes té al voltant
        int[] numbers = _board.CountCursedNeighbours(cursed);

        //Recorro les tombes
        for (int i = 0; i < gravestones.Length; i++)
        {
            //Tomba maleïda
            gravestones[i].isCursed = cursed[i];
            //Quantes maleïdes té al voltant
            gravestones[i].cursedNeighbours = numbers[i];


        }

    }

    // Obro una tomba segura i, si ja les he obert totes sense fallar, obro la porta
    private void OpenSafe(int index)
    {
        gravestones[index].Open();
        _safeOpened++;
        Debug.Log("[GravestonesLogic] Tomba " + index + " segura, té " + gravestones[index].cursedNeighbours + " maleïdes al voltant. Portes " + _safeOpened + " de " + (gravestones.Length - cursedCount));

        //He obert totes les segures
        if (_safeOpened == gravestones.Length - cursedCount)
        {
            Debug.Log("[GravestonesLogic] Puzle completat, obro la porta");
            //Obro la porta
            ActivateObjects(true);
        }
    }

    // Trec la interacció a totes les tombes perquè no surti el botó mentre hi ha fantasmes
    private void LockBoard()
    {
        foreach (var gravestone in gravestones)
        {
            gravestone.Lock();
        }
    }

    // Quan el jugador ha matat tots els fantasmes, espero una mica i reinicio el tauler
    private void OnGhostsDefeated()
    {
        Debug.Log("[GravestonesLogic] Fantasmes derrotats, reinicio el tauler en " + resetDelay + " segons");
        Invoke(nameof(ResetBoard), resetDelay);
    }

    // Reinicio el tauler després de fallar, les tombes tornen a ser interactuables i desbloquejo el tauler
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
}
