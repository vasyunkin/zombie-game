using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ZombieGame
{
    public enum MatchState
    {
        Playing,
        Paused,
        GameOver
    }

    public sealed class MatchController : MonoBehaviour
    {
        [SerializeField] private PlayerMovement player;
        [SerializeField] private Flamethrower weapon;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private CoinSpawner coinSpawner;

        private readonly MatchStats stats = new();
        private RecordStorage records;
        private bool saved;
        private bool loading;

        public MatchState State { get; private set; }
        public MatchResult Result => stats.Result;
        public int Coins { get; private set; }
        public event Action<double> TimeChanged;
        public event Action<int> KillsChanged;
        public event Action<int> CoinsChanged;
        public event Action<MatchState> StateChanged;

        private void Awake()
        {
            records = new RecordStorage();
            Time.timeScale = 1f;
        }

        private void OnEnable()
        {
            player.HitByEnemy += Lose;
            weapon.EnemyKilled += CountKill;
        }

        private void OnDisable()
        {
            player.HitByEnemy -= Lose;
            weapon.EnemyKilled -= CountKill;
        }

        private void Update()
        {
            if (loading)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                TogglePause();
                return;
            }

            if (State != MatchState.Playing)
                return;

            if (stats.Advance(Time.deltaTime))
                TimeChanged?.Invoke(stats.Seconds);

            spawner.Tick(stats.Seconds);
            coinSpawner.Tick(stats.Seconds, this);
        }

        public void TogglePause()
        {
            if (loading)
                return;

            if (State == MatchState.Playing)
                ChangeState(MatchState.Paused);
            else if (State == MatchState.Paused)
                ChangeState(MatchState.Playing);
        }

        public void ContinueFromUi()
        {
            if (State != MatchState.Paused || loading)
                return;

            weapon.SuppressUntilRelease();
            ChangeState(MatchState.Playing);
        }

        public void ReturnToMenu()
        {
            if (State == MatchState.Playing || loading)
                return;

            SaveResult();
            LoadScene("MainMenu");
        }

        public void Restart()
        {
            if (State == MatchState.GameOver && !loading)
                LoadScene("Game");
        }

        private void Lose()
        {
            if (State != MatchState.Playing || loading)
                return;

            ChangeState(MatchState.GameOver);
            SaveResult();
        }

        private void CountKill()
        {
            if (State != MatchState.Playing || loading)
                return;

            stats.AddKill();
            KillsChanged?.Invoke(stats.Kills);
        }

        public bool TryCollectCoin()
        {
            if (State != MatchState.Playing || loading)
                return false;

            Coins++;
            CoinsChanged?.Invoke(Coins);
            return true;
        }

        private void SaveResult()
        {
            if (saved)
                return;

            saved = true;
            records.Add(Result);
        }

        private void ChangeState(MatchState next)
        {
            State = next;
            bool playing = next == MatchState.Playing;
            Time.timeScale = playing ? 1f : 0f;
            player.enabled = playing;
            weapon.enabled = playing;
            StateChanged?.Invoke(next);
        }

        private void LoadScene(string name)
        {
            loading = true;
            SceneManager.LoadScene(name);
        }
    }
}
