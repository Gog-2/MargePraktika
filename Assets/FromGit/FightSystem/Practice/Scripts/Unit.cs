using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Сurrency;

namespace KTs.Practice.Scripts
{
    public class UnitPhysicsMaterial : PhysicsMaterial
    {
        public readonly Unit Owner;

        public UnitPhysicsMaterial(Unit owner)
        {
            Owner = owner;
        }
    }

    [Serializable]
    public struct UnitConfig
    {
        public int Health;
        public int Defence;
        public int Damage;
    }

    public class Unit : MonoBehaviour, IInteractable
    {
        [SerializeField] private Collider _collider;
        [SerializeField] private HitConfig _hitConfig;
        [SerializeField] private UnitConfig _unitConfig;
        [SerializeField] private Vector3 _hitboxPosition;
        [SerializeField] private int _reward;

        private void Awake()
        {
            _collider.sharedMaterial = new UnitPhysicsMaterial(this);
        }

        public void TakeDamage(int damage)
        {
            (_unitConfig.Defence, damage) = (Mathf.Max(_unitConfig.Defence - damage, 0), Mathf.Max(damage - _unitConfig.Defence, 0));
            _unitConfig.Health -= damage;

            if (_unitConfig.Health <= 0)
                Die();
        }

        public void Attack()
        {
            HitService.Hit(_hitConfig,
                transform.position + transform.forward * _hitboxPosition.z + transform.right * _hitboxPosition.x + transform.up * _hitboxPosition.y,
                transform.rotation,
                onHit: c =>
                {
                    if (c.sharedMaterial is UnitPhysicsMaterial unitPhysicsMaterial)
                    {
                        var unit = unitPhysicsMaterial.Owner;
                        unit.TakeDamage(_unitConfig.Damage);
                    }
                });
        }

        private void Die()
        {
            S_SpendingCurrency.AddCurrency(TypeCurrency.Gold, _reward);
            gameObject.SetActive(false);
        }
#if UNITY_EDITOR
        public void Interact()
        {
            Die();
            Debug.Log("Used editor kill");
        } 
#endif
    }
}