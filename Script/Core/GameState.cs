namespace DistortionProtocol
{
    public enum GameState
    {
        Exploration,
        Dialogue,
        Cutscene,
        Battle,
        Paused,
        GameOver
    }

    public enum BattleState
    {
        Idle,
        Start,
        PlayerTurn,
        EnemyTurn,
        Win,
        Lose
    }
}
