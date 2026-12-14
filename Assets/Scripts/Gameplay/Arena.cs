using UnityEngine;

namespace ZombieGame
{
    public sealed class Arena : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Camera arenaCamera;
        [SerializeField] private Transform outline;
        [SerializeField] private Transform floor;

        private const float OutlineWidth = 0.07f;
        private const float CameraPadding = 1.12f;

        public Vector2 Center => transform.position;
        public float Radius => config.arenaRadius;

        public Vector2 Constrain(Vector2 position, float colliderRadius)
        {
            return Center + Vector2.ClampMagnitude(position - Center, Mathf.Max(0f, Radius - colliderRadius));
        }

        private void LateUpdate()
        {
            outline.localScale = Vector3.one * (2f * Radius);
            floor.localScale = Vector3.one * (2f * (Radius - OutlineWidth));
            arenaCamera.orthographicSize = Radius * CameraPadding / Mathf.Min(1f, arenaCamera.aspect);
        }
    }
}
