using Gameplay.Interactions;
using Gameplay.Systems;
using UnityEngine;


public class MedkitInteraction : MonoBehaviour
{
    // Vida que recupera el jugador en fer servir la farmaciola
    public float healAmount = 50f;

    private Interactable _interactable;
    private Animator _animator;

    void Awake()
    {
        // Em subscric a la interacció igual que el cofre i la palanca
        _interactable = GetComponent<Interactable>();
        _interactable.OnInteract += Interact;

        // Agafo l'Animator per obrir la tapa, igual que el cofre
        _animator = GetComponent<Animator>();
    }

    // S'executa quan el jugador interactua amb el botiquín 
    private void Interact(CharacterInteractor interactor)
    {
        // El Damageable és al mateix GameObject que el CharacterInteractor (el jugador)
        Damageable damageable = interactor.GetComponent<Damageable>();
        if (damageable == null)
        {
            return;
        }

        // Si ja té la vida plena no gasto el botiquín
        if (damageable.CurrentHitpoints >= damageable.MaxHitpoints)
        {
            Debug.Log("[MedkitInteraction] Ja tens la vida plena");
            return;
        }

        // Curo el jugador; el Damageable avisa la barra de vida perquè s'actualitzi
        damageable.Heal(healAmount);

        // Trec la interacció perquè només es pugui fer servir una vegada i s'amagui el prompt
        _interactable.InteractionEnabled = false;

        // Animació d'obrir
        _animator.SetTrigger("Open");
    }
}