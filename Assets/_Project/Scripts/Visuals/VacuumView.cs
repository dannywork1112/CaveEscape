using UnityEngine;

namespace CaveEscape
{
    /// <summary>손에 든 청소기 프리팹. 카메라에 붙어 있고 입구 끝(프리팹 원점)이 노즐 위치에 온다.</summary>
    public sealed class VacuumView
    {
        readonly VacuumViewSettings _settings;
        readonly GameObject _root;

        public VacuumView(Transform camera, VacuumViewSettings settings, GameObject prefab)
        {
            _settings = settings;
            if (prefab != null) _root = Object.Instantiate(prefab, camera, false);
            else Debug.LogError("청소기 프리팹이 없습니다. Tools > Cave Escape > 무기·청소기 프리팹 만들기를 실행해 주세요.");
        }

        public void Update(bool show, float aimDistance)
        {
            if (_root == null) return;
            _root.SetActive(show);
            if (!show) return;

            // 입구가 조준선 위의 한 점을 향하도록 청소기 전체를 입구를 축으로 기울인다.
            Vector3 nozzle = _settings.NozzleLocal;
            Vector3 toAim = new Vector3(0f, 0f, aimDistance) - nozzle;
            Quaternion aim = Quaternion.LookRotation(toAim.normalized) * Quaternion.Euler(_settings.HeadTilt);
            _root.transform.localPosition = nozzle + aim * new Vector3(0f, 0f, -_settings.HeadSetback);
            _root.transform.localRotation = aim;
        }
    }
}
