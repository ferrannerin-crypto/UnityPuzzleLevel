using System.Collections.Generic;
using Gameplay.Systems;
using UnityEngine;
using UnityEngine.Events;


public class GhostSpawner : MonoBehaviour
{
    // El prefab del fantasma que faig aparèixer
    public GameObject ghostPrefab;

    // Un punt per fantasma: amb dos punts en surten dos
    public Transform[] spawnPoints;

    // El jugador, perquè els fantasmes nous sàpiguen a qui perseguir
    public Transform player;

    // Segons que espero abans d'esborrar els fantasmes morts, perquè es vegi l'animació de mort
    public float destroyDelay = 2f;

    // Aviso qui m'escolti (GravestonesLogic) que ja no en queda cap de viu
    public UnityAction OnAllGhostsDead;

    // Els fantasmes que he creat aquesta vegada, per esborrar-los al final
    private List<GameObject> _spawnedGhosts = new List<GameObject>();

    // Quants en queden de vius
    private int _ghostsAlive = 0;

    public void SpawnGhosts()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            // Creo el fantasma al punt i me'l guardo
            GameObject ghost = Instantiate(ghostPrefab, spawnPoint.position, spawnPoint.rotation);
            _spawnedGhosts.Add(ghost);
            _ghostsAlive++;

            // Un prefab no pot guardar objectes de l'escena, així que li dic jo qui és el jugador
            AIBrain brain = ghost.GetComponent<AIBrain>();
            if (brain != null)
            {
                brain.target = player;
            }

            // Escolto quan mor, igual que fa DeathBehaviour
            Damageable damageable = ghost.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.OnDeath += OnGhostDeath;
            }
        }

        Debug.Log("[GhostSpawner] Han aparegut " + _ghostsAlive + " fantasmes");
    }

    private void OnGhostDeath()
    {
        _ghostsAlive--;
        Debug.Log("[GhostSpawner] Fantasma mort, en queden " + _ghostsAlive);

        // Si encara en queda algun de viu, no faig res més
        if (_ghostsAlive > 0)
        {
            return;
        }

        // Ja són tots morts: els esborro amb una mica de retard
        foreach (GameObject ghost in _spawnedGhosts)
        {
            Destroy(ghost, destroyDelay);
        }
        _spawnedGhosts.Clear();

        // Aviso la lògica que ja es pot tornar a jugar
        OnAllGhostsDead?.Invoke();
    }
}