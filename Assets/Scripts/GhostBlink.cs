using Gameplay.Systems;
using UnityEngine;


public class GhostBlink : MonoBehaviour
{
    // Segons que dura cada fase, la sòlida i la transparent
    public float blinkTime = 1f;

    // Opacitat quan és transparent: 0 seria invisible i 1 del tot sòlid
    [Range(0f, 1f)] public float transparentAlpha = 0.3f;

    // Les peces del model del fantasma (torso, arm-left i arm-right), amb un material Transparent
    [SerializeField] private Renderer[] _ghostRenderers;

    private Damageable _damageable;

    // Compto quant temps porto a la fase actual
    private float _timer = 0f;

    // Començo sòlid
    private bool _isSolid = true;

    void Awake()
    {
        // Busco el Damageable per dir-li quan pot rebre mal, igual que DeathBehaviour
        _damageable = GetComponent<Damageable>();
        if (_damageable == null)
        {
            Debug.LogError("[GhostBlink] Damageable is null! Add a Damageable component to the GameObject.");
            return;
        }

        // Quan mor, deixo de parpellejar
        _damageable.OnDeath += OnGhostDeath;
    }

    void Update()
    {
        // Sumo el temps que ha passat des de l'últim frame
        _timer += Time.deltaTime;

        // Quan s'acaba la fase, canvio a l'altra i torno a comptar des de zero
        if (_timer >= blinkTime)
        {
            _timer = 0f;
            SetSolid(!_isSolid);
        }
    }

    private void SetSolid(bool solid)
    {
        _isSolid = solid;

        // Si és sòlid, opacitat completa; si no, la transparència que he triat a l'Inspector
        float alpha = transparentAlpha;
        if (solid)
        {
            alpha = 1f;
        }

        // Canvio l'alfa del color de cada peça (a URP, material.color és el Base Color)
        foreach (Renderer ghostRenderer in _ghostRenderers)
        {
            // Faig servir .material i no .sharedMaterial perquè Unity em doni una còpia només per a aquest fantasma
            Color color = ghostRenderer.material.color;
            color.a = alpha;
            ghostRenderer.material.color = color;
        }

        // Només li poden fer mal quan és sòlid (canTakeDamage ja ve al Damageable del Jordi)
        _damageable.canTakeDamage = solid;
    }

    private void OnGhostDeath()
    {
        // Si mor mentre és transparent, el torno a fer sòlid perquè es vegi bé l'animació de mort
        SetSolid(true);

        // Apago aquest script perquè l'Update deixi de comptar
        enabled = false;
    }
}