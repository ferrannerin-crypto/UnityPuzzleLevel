using Gameplay.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerRespawn : MonoBehaviour
{
    
    [SerializeField] private float respawnDelay = 2f;

    private Damageable _damageable;

    void Awake()
    {
        
        _damageable = GetComponent<Damageable>();
        if (_damageable == null)
        {
            return;
        }
        _damageable.OnDeath += OnPlayerDeath;
    }

    
    private void OnPlayerDeath()
    {
        Invoke(nameof(RestartLevel), respawnDelay);
    }

    // Es torna a carregar l'escena
    private void RestartLevel()
    {
        SceneManager.LoadScene("Trap Level");
    }
}