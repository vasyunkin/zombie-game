using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ZombieGame
{
    public sealed class MenuRecords : MonoBehaviour
    {
        [SerializeField] private Text rows;

        private void OnEnable()
        {
            Cursor.visible = true;
            var results = new RecordStorage().Load();
            if (results.Count == 0)
            {
                rows.text = "Нет данных о ваших рекордах";
                return;
            }

            var text = new StringBuilder();
            for (int i = 0; i < results.Count; i++)
            {
                var result = results[i];
                text.AppendLine($"{i + 1}.    {MatchStats.FormatTime(result.seconds)}    ·    Убито: {result.kills}");
            }

            rows.text = text.ToString().TrimEnd();
        }
    }
}
