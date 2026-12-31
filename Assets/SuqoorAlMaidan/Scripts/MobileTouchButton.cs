using UnityEngine;
using UnityEngine.EventSystems;

namespace SuqoorAlMaidan
{
    public enum MobileButtonAction { None, Up, Down, Left, Right, Fire, Sprint, Jump, Reload, Weapon1, Weapon2, Weapon3, Vehicle }

    public class MobileTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public MobileButtonAction action;
        public void OnPointerDown(PointerEventData eventData)
        {
            SetState(true);
            if (action == MobileButtonAction.Jump) MobileInputBridge.PressJump();
            if (action == MobileButtonAction.Reload) MobileInputBridge.PressReload();
            if (action == MobileButtonAction.Vehicle) VehicleInput.PressEnter();
            WeaponController weapon = FindObjectOfType<WeaponController>();
            if (weapon && action == MobileButtonAction.Weapon1) weapon.SwitchWeapon(0);
            if (weapon && action == MobileButtonAction.Weapon2) weapon.SwitchWeapon(1);
            if (weapon && action == MobileButtonAction.Weapon3) weapon.SwitchWeapon(2);
        }
        public void OnPointerUp(PointerEventData eventData) => SetState(false);
        public void OnPointerExit(PointerEventData eventData) => SetState(false);

        private void OnDisable() => SetState(false);

        private void SetState(bool pressed)
        {
            switch (action)
            {
                case MobileButtonAction.Up: MobileInputBridge.Vertical = pressed ? 1f : 0f; break;
                case MobileButtonAction.Down: MobileInputBridge.Vertical = pressed ? -1f : 0f; break;
                case MobileButtonAction.Left: MobileInputBridge.Horizontal = pressed ? -1f : 0f; break;
                case MobileButtonAction.Right: MobileInputBridge.Horizontal = pressed ? 1f : 0f; break;
                case MobileButtonAction.Fire: MobileInputBridge.Fire = pressed; break;
                case MobileButtonAction.Sprint: MobileInputBridge.Sprint = pressed; break;
            }
        }
    }
}
