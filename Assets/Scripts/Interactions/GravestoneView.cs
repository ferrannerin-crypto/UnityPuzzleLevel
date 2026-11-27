using UnityEngine;


[RequireComponent(typeof(Animator))]
public class GravestoneView : MonoBehaviour
{
    private Animator _animator;
    private GravestoneController _gravestone;

    void Awake()
    {
        _animator = GetComponent<Animator>();

        // Escucho a la tumba igual que PressurePlateView escucha a la placa
        if (TryGetComponent(out _gravestone))
        {
            _gravestone.ToActivate.AddListener(OnOpened);
        }
    }

    // Cuando abren la tumba lanzo la animación que toca según si estaba maldita
    private void OnOpened(ActivatorBase.ActivatorInfo info)
    {
        _animator.SetTrigger(_gravestone.isCursed ? "Cursed" : "Safe");
    }
}