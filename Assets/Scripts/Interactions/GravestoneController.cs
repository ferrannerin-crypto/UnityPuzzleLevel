using Gameplay.Interactions;
using UnityEngine;
using UnityEngine.Events;

// Tomba del buscamines: la faig ActivatorBase com la palanca perquè la seva vista la pugui escoltar
public class GravestoneController : ActivatorBase
{
    // Ho decideix GravestonesLogic en començar la partida, per això no ho ensenyo a l'Inspector
    [HideInInspector] public bool isCursed = false;

    // Quantes maleïdes té al voltant, també ho calcula GravestonesLogic
    [HideInInspector] public int cursedNeighbours = 0;

    // Aviso la lògica que el jugador em vol obrir; és ella qui decideix què passa
    public UnityAction<GravestoneController> OnOpenRequested;

    // Faig servir _isActivated d'ActivatorBase per saber si estic oberta
    public bool IsOpen => _isActivated;

    private Interactable _interactable;

    void Awake()
    {
        // Em subscric a la interacció igual que a la palanca i al cofre
        _interactable = GetComponent<Interactable>();
        _interactable.OnInteract += RequestOpen;
    }

    // No m'obro jo sola: la primera vegada la lògica encara ha de repartir les maleïdes
    private void RequestOpen(CharacterInteractor interactor)
    {
        OnOpenRequested?.Invoke(this);
    }

    // La lògica m'obre quan ja sap si sóc maleïda i quantes en tinc al voltant
    public void Open()
    {
        if (_isActivated)
        {
            return;
        }

        // Una tomba només s'obre una vegada, així que li trec la interacció
        _interactable.InteractionEnabled = false;

        // Aviso la meva vista (i qui m'escolti) que m'han obert
        ActivateObjects(true);
    }

    // La lògica em bloqueja mentre hi ha fantasmes vius; quan em tanqui amb Close() ja torno a ser interactuable
    public void Lock()
    {
        _interactable.InteractionEnabled = false;
    }

    // La lògica em tanca quan el jugador falla i el tauler torna a començar
    public void Close()
    {
        // Oblido què era, a la següent partida es torna a decidir
        isCursed = false;
        cursedNeighbours = 0;
        _interactable.InteractionEnabled = true;

        // Si no estava oberta no hi ha res a desfer a la vista
        if (!_isActivated)
        {
            return;
        }

        // Aviso la meva vista que m'han tancat perquè torni a com estava
        ActivateObjects(false);
    }
}