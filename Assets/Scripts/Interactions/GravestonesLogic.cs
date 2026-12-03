using System.Collections.Generic;
using UnityEngine;


public class GravestonesLogic : ActivatorBase
{
    
    public GravestoneController[] gravestones; //Tombes

   
    public int columns = 4; //Columnes de tombes

    
    public List<GameObject> TrapsToActivate = new List<GameObject>(); //Trampa

   
    public float resetDelay = 1.5f; //Temps de reinici al fallar

    
    private int cursedCount = 3; //Tombes maleïdes

    private GravestonesBoard _board; 

    private GravestonesSolver _solver;

    private bool _boardGenerated = false; //Estat principal abans de pulsar una tomba
    private int _safeOpened = 0; //Número de tombes segures obertes

    private bool _isResetting = false; //Bloqueig de les tombes deprés de fallar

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
    }

    
    private void HandleOpenRequest(GravestoneController gravestone)
    {
        
        if (_isActivated || _isResetting || gravestone.IsOpen)
        {
            return; // Si ja està resolt, estic reiniciant o la tomba ja estava oberta, no faig res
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
            // Si la tomba clicada es dolenta, es pinta de vermell, activo el spawner i bloquejo el tauler
            Debug.Log("[GravestonesLogic] La tomba " + index + " era maleïda. Reinicio en " + resetDelay + " segons");
            gravestone.Open();
            //ActivateTraps();
            _isResetting = true;
            Invoke(nameof(ResetBoard), resetDelay);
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

    // Reinicio el tauler després de fallar, no es poden interactuar i desbloquejo el tauler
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

    // Activo l'spawner
    /*private void ActivateTraps()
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
    }*/
}
