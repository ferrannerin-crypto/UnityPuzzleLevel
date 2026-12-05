using Gameplay.Character;
using Gameplay.Interactions;
using Gameplay.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PlayerVictory : MonoBehaviour
{
    // Monedes que cal tenir per guanyar
    public int coinsToWin = 15;

    // El panell de victòria 
    public GameObject victoryPanel;

    private Inventory _inventory;

    // Me'l guardo perquè no es pugui guanyar dues vegades
    private bool _hasWon = false;

    void Awake()
    {
        // Busco l'inventari del jugador, que és on es guarden les monedes
        _inventory = GetComponent<Inventory>();
        if (_inventory == null)
        {
            Debug.LogError("[PlayerVictory] Inventory is null! Add an Inventory component to the GameObject.");
            return;
        }

        // Cada vegada que canvien les monedes, comprovo si ja he guanyat
        _inventory.OnInventoryUpdated += CheckVictory;
    }

    void Update()
    {
        // Un cop he guanyat, amb la R torno a començar el nivell
        if (_hasWon && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void CheckVictory()
    {
        // Si ja he guanyat, no faig res més
        if (_hasWon)
        {
            return;
        }

        // Si ja tinc les monedes que calen, guanyo
        if (_inventory.GetCoins() >= coinsToWin)
        {
            Win();
        }
    }

    private void Win()
    {
        _hasWon = true;
        Debug.Log("[PlayerVictory] Has guanyat amb " + _inventory.GetCoins() + " monedes");

        // Paro el jugador igual que fa DeathBehaviour quan mor
        CharacterMovement movement = GetComponent<CharacterMovement>();
        if (movement != null)
        {
            movement.SetMovementEnabled(false);
        }

        CharacterInteractor interactor = GetComponent<CharacterInteractor>();
        if (interactor != null)
        {
            interactor.SetInteractionEnabled(false);
        }

        CharacterHabilities habilities = GetComponent<CharacterHabilities>();
        if (habilities != null)
        {
            habilities.SetHabilitiesEnabled(false);
        }

        // Faig que no em puguin fer mal, perquè cap enemic ni trampa em mati 
        Damageable damageable = GetComponent<Damageable>();
        if (damageable != null)
        {
            damageable.canTakeDamage = false;
        }

        // Ensenyo el panell de victòria
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }
}