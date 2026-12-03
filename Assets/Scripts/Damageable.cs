using UnityEngine;
using UnityEngine.Events;

namespace  Gameplay.Systems
{
    public class Damageable : MonoBehaviour
    {
        public float CurrentHitpoints => _currentHitpoints;
        [SerializeField] float _currentHitpoints;

        public float MaxHitpoints => _maxHitpoints;
        [SerializeField] float _maxHitpoints = 200f;

        bool IsDead => _isDead;
        bool _isDead = false;

        public bool canTakeDamage = true;
        public bool inmortal = false;

        //Events
        public UnityAction OnDeath;
        public UnityAction<float> OnDamageTaken;

        // Avís quan em curen, perquè la barra de vida s'actualitzi
        public UnityAction<float> OnHealed;

        void Start()
        {
            _currentHitpoints = _maxHitpoints;
        }

        public void TakeDamage(float damage)
        {
            Debug.Log($"[Damageable] {gameObject.name} took {damage} damage.");
            if(_isDead || !canTakeDamage) return;

            _currentHitpoints -= damage;
            if (_currentHitpoints <= 0 && !inmortal)
            {
                Die();
            }

            OnDamageTaken?.Invoke(damage);

            _currentHitpoints = Mathf.Clamp(_currentHitpoints, 0, _maxHitpoints); //If the Damageable heals, limit the values between 0 and maxHitpoints.
        }

        // Sumo vida sense passar del màxim i aviso que m'han curat
        public void Heal(float amount)
        {
            // Si ja estic mort no em puc curar
            if (_isDead) return;

            // Sumo la vida i la limito entre 0 i el màxim
            _currentHitpoints = Mathf.Clamp(_currentHitpoints + amount, 0, _maxHitpoints);

            // Aviso qui m'escolti (la barra de vida) que m'han curat
            OnHealed?.Invoke(amount);
        }

        private void Die()
        {
            Debug.Log($"{gameObject.name} has died.");
            _isDead = true;
            OnDeath?.Invoke();
        }
    }
}