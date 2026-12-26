using Unity.Entities;
using UnityEngine;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    /// <summary>
    /// 동굴 서브씬에 둔다(메뉴: Tools > Cave Escape > 동굴 맵 > 4 서브씬 블록 굽기).
    /// 서브씬을 구울 때 암벽 블록 엔티티를 미리 만들어 서브씬 안에 넣는다.
    /// </summary>
    public class CaveBlocksAuthoring : MonoBehaviour
    {
        public GameObject BlockPrefab;
        [Tooltip("미리 만든 지형 파일. 바뀌면 다시 굽는다.")]
        public TextAsset Map;

        /// <summary>인스펙터 값을 ECS 컴포넌트로 굽는다.</summary>
        class Baker : Baker<CaveBlocksAuthoring>
        {
            public override void Bake(CaveBlocksAuthoring a)
            {
                if (a.BlockPrefab == null) return;
                if (a.Map != null) DependsOn(a.Map);
                // 방 배치 파일이 바뀌어도 다시 굽는다.
#if UNITY_EDITOR
                TextAsset rooms = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Resources/CaveRooms.json");
                if (rooms != null) DependsOn(rooms);
#endif

                EcsEntity prefab = GetEntity(a.BlockPrefab, TransformUsageFlags.Dynamic);
                EcsEntity entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new CaveBlocksRequest { Prefab = prefab });
            }
        }
    }
}
