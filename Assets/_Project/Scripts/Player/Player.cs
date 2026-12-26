using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>플레이어: 조작을 읽어 이동과 도구에 전달한다. 도구가 무슨 일을 하는지는 모른다.</summary>
    public sealed class Player : IDisposable
    {
        public Player(PlayerMovement movement, PlayerTools tools)
        {
            Movement = movement;
            Tools = tools;
        }

        public PlayerMovement Movement { get; }
        public PlayerTools Tools { get; }

        /// <summary>1번은 마지막 무기, 2번은 청소기.</summary>
        public void HandleEquipKeys(Keyboard key, bool actionLocked, bool skillBusy)
        {
            WeaponInventory inventory = Tools.Inventory;
            if (!actionLocked && key.digit1Key.wasPressedThisFrame) inventory.Equip(inventory.Slot);
            if (!skillBusy && key.digit2Key.wasPressedThisFrame) inventory.EquipVacuum(); // 청소기는 평타 후딜 중에도 바꿀 수 있다
        }

        public void Walk(Keyboard key, Mouse mouse, in VoxelGrid grid, bool canLook, float speedMultiplier)
        {
            if (canLook) Movement.Look(mouse.delta.ReadValue());

            var input = new Vector3(
                (key.dKey.isPressed ? 1f : 0f) - (key.aKey.isPressed ? 1f : 0f), 0f,
                (key.wKey.isPressed ? 1f : 0f) - (key.sKey.isPressed ? 1f : 0f));
            Movement.Move(grid, input, key.leftShiftKey.isPressed, speedMultiplier);
        }

        public ToolInput ReadToolInput(Mouse mouse, bool enabled) => new ToolInput(enabled,
            mouse.leftButton.wasPressedThisFrame, mouse.leftButton.isPressed,
            mouse.rightButton.wasPressedThisFrame, mouse.rightButton.isPressed);

        /// <summary>E: 설비 사용.</summary>
        public bool InteractPressed(Keyboard key) => key.eKey.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked;

        /// <summary>F: 조사.</summary>
        public bool InspectPressed(Keyboard key) => key.fKey.wasPressedThisFrame;

        public void Dispose() => Movement.Dispose();
    }
}
