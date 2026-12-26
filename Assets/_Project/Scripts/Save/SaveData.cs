using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>저장 파일 한 개의 내용.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;

        // 진행
        public int Clues;
        public float PlaySeconds;
        public int[] Pipes;

        // 소유
        public long Money;
        public StoredPiece[] Cargo;
        public string[] Weapons;
        public int WeaponSlot;
        public bool VacuumEquipped;
        public List<SavedUpgrade> Upgrades = new List<SavedUpgrade>();

        // 위치
        public float3 Feet;
        public float Yaw;
        public float Pitch;

        // 지형
        public int LayoutSignature;
        public float CellSize;
        public string Terrain; // 칸 배열을 압축해 Base64로 적은 것
    }
}
