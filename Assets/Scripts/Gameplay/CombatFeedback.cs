using UnityEngine;

namespace ZombieGame
{
    public sealed class CombatFeedback : MonoBehaviour
    {
        private const float Duration = 0.45f;
        private float elapsed;
        private TextMesh damage;
        private SpriteRenderer death;
        private Color initialColor;

        public static void ShowDamage(Vector2 position, int amount)
        {
            var effect = new GameObject("Damage").AddComponent<CombatFeedback>();
            effect.transform.position = position + Vector2.up * 0.4f;
            var text = effect.gameObject.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.fontSize = 42;
            text.characterSize = 0.075f;
            text.text = $"-{amount}";
            text.color = new Color32(217, 213, 197, 255);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var renderer = text.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = text.font.material;
            renderer.sortingOrder = 5;
            effect.damage = text;
            effect.initialColor = text.color;
        }

        public static void ShowDeath(Vector2 position, Sprite circle)
        {
            var effect = new GameObject("Enemy Death").AddComponent<CombatFeedback>();
            effect.transform.position = position;
            effect.transform.localScale = Vector3.one * 0.3f;
            var renderer = effect.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = circle;
            renderer.color = new Color32(166, 145, 105, 166);
            renderer.sortingOrder = 3;
            effect.death = renderer;
            effect.initialColor = renderer.color;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Duration);
            var color = initialColor;
            color.a *= 1f - t;

            if (damage != null)
            {
                transform.position += Vector3.up * (Time.deltaTime * 0.75f);
                damage.color = color;
            }
            else
            {
                transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 0.86f, t);
                death.color = color;
            }

            if (t >= 1f)
                Destroy(gameObject);
        }
    }
}
