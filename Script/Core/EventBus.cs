using System;
using UnityEngine;

namespace DistortionProtocol
{
    public static class EventBus
    {
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnBattleStarted;
        public static event Action OnBattleEnded;
        public static event Action<bool> OnBattleResult;
        public static event Action OnPlayerDamaged;
        public static event Action OnPlayerDied;
        public static event Action OnCoreDestroyed;
        public static event Action<int> OnEnemyDamaged;
        public static event Action OnEnemyDied;
        public static event Action<string> OnDialogueStarted;
        public static event Action OnDialogueEnded;
        public static event Action OnCutsceneStarted;
        public static event Action OnCutsceneEnded;
        public static event Action<float> OnPlayerHealthChanged;
        public static event Action<float> OnCoreHealthChanged;
        public static event Action<int> OnWarningCountdown;
        public static event Action OnPlayerEnteredBoundary;
        public static event Action OnPlayerExitedBoundary;
        public static event Action<Vector3> OnMissileStrike;
        public static event Action<int, int> OnScoreChanged;
        public static event Action<AudioType> OnPlaySFX;
        public static event Action<string> OnPlayMusic;
        public static event Action<string, float> OnShowMissionLog;
        public static event Action OnHideMissionLog;
        public static event Action<string> OnSetObjective;
        public static event Action<bool> OnShowWaypoint;
        public static event Action<Vector3> OnUpdateWaypointTarget;
        public static event Action OnInvisibleEnemyDetected;
        public static event Action<string> OnShowCombatMessage;
        public static event Action<float> OnSlowMotion;
        public static event Action<bool, ShieldState> OnShieldStateChanged;
        public static event Action<bool, int> OnScoreMultiplier;
        public static event Action<string> OnPlayerHealed;

        public static void RaiseGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void RaiseBattleStarted() => OnBattleStarted?.Invoke();
        public static void RaiseBattleEnded() => OnBattleEnded?.Invoke();
        public static void RaiseBattleResult(bool won) => OnBattleResult?.Invoke(won);
        public static void RaisePlayerDamaged() => OnPlayerDamaged?.Invoke();
        public static void RaisePlayerDied() => OnPlayerDied?.Invoke();
        public static void RaiseCoreDestroyed() => OnCoreDestroyed?.Invoke();
        public static void RaiseEnemyDamaged(int hp) => OnEnemyDamaged?.Invoke(hp);
        public static void RaiseEnemyDied() => OnEnemyDied?.Invoke();
        public static void RaiseDialogueStarted(string id) => OnDialogueStarted?.Invoke(id);
        public static void RaiseDialogueEnded() => OnDialogueEnded?.Invoke();
        public static void RaiseCutsceneStarted() => OnCutsceneStarted?.Invoke();
        public static void RaiseCutsceneEnded() => OnCutsceneEnded?.Invoke();
        public static void RaisePlayerHealthChanged(float pct) => OnPlayerHealthChanged?.Invoke(pct);
        public static void RaiseCoreHealthChanged(float pct) => OnCoreHealthChanged?.Invoke(pct);
        public static void RaiseWarningCountdown(int sec) => OnWarningCountdown?.Invoke(sec);
        public static void RaisePlayerEnteredBoundary() => OnPlayerEnteredBoundary?.Invoke();
        public static void RaisePlayerExitedBoundary() => OnPlayerExitedBoundary?.Invoke();
        public static void RaiseMissileStrike(Vector3 pos) => OnMissileStrike?.Invoke(pos);
        public static void RaiseScoreChanged(int score, int high) => OnScoreChanged?.Invoke(score, high);
        public static void RaisePlaySFX(AudioType type) => OnPlaySFX?.Invoke(type);
        public static void RaisePlayMusic(string track) => OnPlayMusic?.Invoke(track);
        public static void RaiseShowMissionLog(string text, float duration) => OnShowMissionLog?.Invoke(text, duration);
        public static void RaiseHideMissionLog() => OnHideMissionLog?.Invoke();
        public static void RaiseSetObjective(string text) => OnSetObjective?.Invoke(text);
        public static void RaiseShowWaypoint(bool active) => OnShowWaypoint?.Invoke(active);
        public static void RaiseUpdateWaypointTarget(Vector3 pos) => OnUpdateWaypointTarget?.Invoke(pos);
        public static void RaiseInvisibleEnemyDetected() => OnInvisibleEnemyDetected?.Invoke();
        public static void RaiseShowCombatMessage(string msg) => OnShowCombatMessage?.Invoke(msg);
        public static void RaiseSlowMotion(float timeScale) => OnSlowMotion?.Invoke(timeScale);
        public static void RaiseShieldStateChanged(bool isPlayer, ShieldState state) => OnShieldStateChanged?.Invoke(isPlayer, state);
        public static void RaiseScoreMultiplier(bool active, int multiplier) => OnScoreMultiplier?.Invoke(active, multiplier);
        public static void RaisePlayerHealed(string msg) => OnPlayerHealed?.Invoke(msg);
    }

    public enum AudioType
    {
        Attack,
        Hit,
        Explosion,
        Warning,
        CoreDestroyed,
        BossSpawn,
        Glitch,
        UIBeep,
        MissileStrike,
        Footstep,
        Heal,
        ShieldUp,
        ShieldBreak,
        Stun,
        Victory
    }
}
