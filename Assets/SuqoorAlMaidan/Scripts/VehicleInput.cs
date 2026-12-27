using UnityEngine;

namespace SuqoorAlMaidan
{
    public static class VehicleInput
    {
        public static bool EnterPressed { get; private set; }
        public static void PressEnter() => EnterPressed = true;
        public static bool ConsumeEnter() { bool value = EnterPressed; EnterPressed = false; return value; }
        public static void Reset() => EnterPressed = false;
    }
}
