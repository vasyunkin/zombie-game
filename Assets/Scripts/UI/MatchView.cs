using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ZombieGame
{
    public sealed class MatchView : MonoBehaviour
    {
        [SerializeField] private MatchController match;
        [SerializeField] private Text time;
        [SerializeField] private Text kills;
        [SerializeField] private Text coins;
        [SerializeField] private Text finalTime;
        [SerializeField] private Text finalKills;
        [SerializeField] private GameObject pause;
        [SerializeField] private GameObject gameOver;
        [SerializeField] private RectTransform crosshair;

        private void OnEnable()
        {
            match.TimeChanged += ShowTime;
            match.KillsChanged += ShowKills;
            match.CoinsChanged += ShowCoins;
            match.StateChanged += ShowState;
            ShowTime(match.Result.seconds);
            ShowKills(match.Result.kills);
            ShowCoins(match.Coins);
            ShowState(match.State);
        }

        private void OnDisable()
        {
            match.TimeChanged -= ShowTime;
            match.KillsChanged -= ShowKills;
            match.CoinsChanged -= ShowCoins;
            match.StateChanged -= ShowState;
            Cursor.visible = true;
        }

        private void Update()
        {
            if (crosshair.gameObject.activeSelf && Mouse.current != null &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)crosshair.parent, Mouse.current.position.ReadValue(), null, out Vector2 position))
                crosshair.anchoredPosition = position;
        }

        private void ShowTime(double seconds) => time.text = MatchStats.FormatTime(seconds);
        private void ShowKills(int count) => kills.text = count.ToString();

        private void ShowCoins(int count) => coins.text = $"Монеты: {count}";

        private void ShowState(MatchState state)
        {
            bool playing = state == MatchState.Playing;
            pause.SetActive(state == MatchState.Paused);
            gameOver.SetActive(state == MatchState.GameOver);

            if (state == MatchState.GameOver)
            {
                MatchResult result = match.Result;
                finalTime.text = $"Время жизни: {MatchStats.FormatTime(result.seconds)}";
                finalKills.text = $"Убито противников: {result.kills}";
            }

            crosshair.gameObject.SetActive(playing);
            Cursor.visible = !playing;
        }
    }
}
