using Gameplay.Interactions;
using UnityEngine;


public class GravestoneController : ActivatorBase
{
    // Marco en el Inspector si esta tumba está maldita
    public bool isCursed = false;

    private Interactable _interactable;

    void Awake()
    {
        // La hago interactuable 
        _interactable = GetComponent<Interactable>();
        _interactable.OnInteract += Open;
    }

    // Se ejecuta cuando el jugador interactúa con la tumba
    private void Open(CharacterInteractor interactor)
    {
        // Una tumba solo se abre una vez, así que le quito la interacción
        _interactable.InteractionEnabled = false;

        // Aviso a quien me escuche (la lógica del puzle) de que me han abierto
        ActivateObjects(true);
    }
}
