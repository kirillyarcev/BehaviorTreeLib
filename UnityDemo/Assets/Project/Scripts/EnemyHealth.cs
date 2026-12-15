using UnityEngine;

namespace UnityDemo
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 100;

        private int _currentHealth;

        private void Start()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;

            Debug.Log($"Здоровье врага: {_currentHealth}");

            if (_currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            Debug.Log("Враг повержен!");
            gameObject.SetActive(false);
        }
    }
}