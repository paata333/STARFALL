namespace Starfall;

// One clear state variable instead of many unrelated booleans
public enum GameState
{
    MainMenu,
    Controls,
    StoryIntro,
    Playing,
    Paused,
    GameOver,
    Victory
}
