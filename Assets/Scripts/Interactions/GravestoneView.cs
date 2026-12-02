using UnityEngine;

// Part visual de la tomba: la separo de la lògica com PressurePlateView, que és el que demana el TODO de LeverController
[RequireComponent(typeof(Animator))]
public class GravestoneView : MonoBehaviour
{
    // Les espelmes de davant de la tomba; n'encenc tantes com maleïdes hi hagi al voltant
    [SerializeField] private GameObject[] candles;

    private Animator _animator;
    private GravestoneController _gravestone;

    void Awake()
    {
        _animator = GetComponent<Animator>();

        // Amago les espelmes en començar; a l'editor les deixo visibles per poder-les col·locar
        HideCandles();

        // Escolto la tomba igual que PressurePlateView escolta la placa
        if (TryGetComponent(out _gravestone))
        {
            _gravestone.ToActivate.AddListener(OnStateChanged);
        }
    }

    // S'executa quan la tomba s'obre (true) o quan es tanca en reiniciar el tauler (false)
    private void OnStateChanged(ActivatorBase.ActivatorInfo info)
    {
        if (info.Activator.IsActivated)
        {
            ShowOpened();
        }
        else
        {
            ShowClosed();
        }
    }

    // La pinto i, si és segura, encenc les espelmes que toquin
    private void ShowOpened()
    {
        // Trec un possible Reset pendent perquè no em torni a Idle just després d'obrir-me
        _animator.ResetTrigger("Reset");

        if (_gravestone.isCursed)
        {
            _animator.SetTrigger("Cursed");
            return;
        }

        _animator.SetTrigger("Safe");

        for (int i = 0; i < _gravestone.cursedNeighbours && i < candles.Length; i++)
        {
            candles[i].SetActive(true);
        }
    }

    // Torno a deixar la tomba com al principi: sense color i sense espelmes
    private void ShowClosed()
    {
        _animator.ResetTrigger("Safe");
        _animator.ResetTrigger("Cursed");
        _animator.SetTrigger("Reset");

        HideCandles();
    }

    // Apago totes les espelmes
    private void HideCandles()
    {
        foreach (var candle in candles)
        {
            candle.SetActive(false);
        }
    }
}