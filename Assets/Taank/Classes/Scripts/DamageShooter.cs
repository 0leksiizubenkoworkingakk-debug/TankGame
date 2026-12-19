using UnityEngine;

namespace Classes.Scripts
{
    public class DamageShooter : MonoBehaviour
    {
        [SerializeField] private Camera _aimCamera;
        [SerializeField, Min(0.1f)] private float _distance = 100f;
        
        private Player _player;

        private void Awake()
        {
            _player = gameObject.GetComponent<Player>();
            
            if (_aimCamera == null)
                _aimCamera = Camera.main;

            if (_aimCamera == null)
            {
                Debug.LogError("Assign Aim Camera in the Inspector.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                Attack(Input.mousePosition);
        }

        private void Attack(Vector3 screenPosition)
        {
            Ray ray = _aimCamera.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, _distance)) return;

            IDamageble target = hit.collider.GetComponentInParent<IDamageble>();


            
            
            if (target == null || hit.collider.TryGetComponent(out Weapon wiapon))
            {
                return;
            }
            
            var damage = _player.AttackEnemy();
            target.Damage(damage);
        }
    }
}