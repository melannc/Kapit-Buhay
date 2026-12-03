public static class GameState
{
    // true only while the pause menu / settings are open
    public static bool IsPaused { get; set; }

    // true while a minigame wants normal controls (movement, pause key) switched off
    public static bool InputLocked { get; set; }
}