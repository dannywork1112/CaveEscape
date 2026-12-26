using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기 한 종류. 기본 공격(타격 프로파일) 하나와 특수 공격 0~2개를 가진다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Weapon Profile", fileName = "WeaponProfile")]
    public class WeaponProfile : ScriptableObject
    {
        [Tooltip("문구 키 (StringTable)")]
        public string NameKey;
        public string DisplayName => StringTable.Get(NameKey);
        [Tooltip("좌클릭 기본 공격")]
        public StrikeProfile Basic;
        [Tooltip("특수 기술. 애니메이션 이벤트의 번호는 이 순서다. 입력과 게이지는 첫 번째를 쓴다")]
        public SkillData[] Specials = new SkillData[0];

        /// <summary>이 무기의 특수 기술. 없으면 null.</summary>
        public SkillData Special => Specials != null && Specials.Length > 0 ? Specials[0] : null;

        [Tooltip("이 번호의 단서를 얻으면 무기를 준다. 0이면 단서로 주지 않는다")]
        public int UnlockClue;

        [Header("휘두르기")]
        [Tooltip("휘두르는 방식")]
        public SwingMotion Motion = SwingMotion.Punch;
        [Tooltip("휘두를 때 나는 소리")]
        public SwingSoundSetting SwingSound = new SwingSoundSetting();

        [Header("모양")]
        [Tooltip("손에 든 모습의 프리팹 (애니메이션 포함)")]
        public WeaponView ViewPrefab;

        [Header("프리팹 생성 도구 전용 (확인 뒤 삭제)")]
        [Tooltip("손에 든 3D 모델 (Motion이 Tool일 때)")]
        public WeaponModelSetting Model = new WeaponModelSetting();
        [Tooltip("상자 부품. 손, 또는 모델이 없는 무기의 모양")]
        public ModelPart[] HeldModel = new ModelPart[0];
    }
}
