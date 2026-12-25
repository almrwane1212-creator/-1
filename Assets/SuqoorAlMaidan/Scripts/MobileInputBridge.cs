using UnityEngine;

namespace SuqoorAlMaidan
{
    public static class MobileInputBridge
    {
        private static float horizontal;
        private static float vertical;
        private static bool fire;
        private static bool sprint;
        public static float Horizontal { get => horizontal; set => horizontal = Mathf.Clamp(value, -1f, 1f); }
        public static float Vertical { get => vertical; set => vertical = Mathf.Clamp(value, -1f, 1f); }
        public static bool Fire { get => fire; set => fire = value; }
        public static bool Sprint { get => sprint; set => sprint = value; }
        public static bool JumpPressed { get; private set; }
        public static bool ReloadPressed { get; private set; }

        public static void PressJump() => JumpPressed = true;
        public static void PressReload() => ReloadPressed = true;
        public static bool ConsumeJump() { bool value = JumpPressed; JumpPressed = false; return value; }
        public static bool ConsumeReload() { bool value = ReloadPressed; ReloadPressed = false; return value; }
        public static void Reset()
        {
            Horizontal = 0f; Vertical = 0f; Fire = false; Sprint = false; JumpPressed = false; ReloadPressed = false;
        }
    }
}
