using UnityEngine;

namespace MisifuAlRescate.Environment
{
    /// <summary>
    /// Plataforma móvil 2D suave (horizontal o vertical) para añadir dinamismo y verticalidad
    /// en los niveles ampliados, transportando a Misifú de forma estable.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform2D : MonoBehaviour
    {
        [SerializeField] private Vector2 moveOffset = new Vector2(5f, 0f);
        [SerializeField] private float cycleSpeed = 0.65f;
        [SerializeField] private float phaseOffset = 0f;

        private Vector3 _startPos;
        private Vector3 _lastPos;

        public void Configure(Vector2 offset, float speed, float phase = 0f)
        {
            moveOffset = offset;
            cycleSpeed = speed;
            phaseOffset = phase;
        }

        private void Awake()
        {
            _startPos = transform.position;
            _lastPos = _startPos;
        }

        private void FixedUpdate()
        {
            float t = Mathf.PingPong(Time.time * cycleSpeed + phaseOffset, 1f);
            float smooth = t * t * (3f - 2f * t);
            Vector3 nextPos = _startPos + (Vector3)(moveOffset * smooth);
            Vector3 delta = nextPos - _lastPos;
            transform.position = nextPos;
            _lastPos = nextPos;

            // Desplaza suavemente al jugador si está parado encima
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child.CompareTag("Player"))
                {
                    // Ya se mueve como hijo del transform
                }
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Player") && collision.transform.position.y > transform.position.y)
                collision.transform.SetParent(transform, true);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Player") && collision.transform.parent == transform)
                collision.transform.SetParent(null, true);
        }
    }
}
