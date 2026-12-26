using Unity.Entities;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>
    /// 성능 확인용 화면 표시. F3으로 끔 → 간단 → 자세히 순서로 바꾼다.
    /// 디버그 빌드와 에디터에서만 <see cref="DebugBootstrap"/>이 붙여 주므로 배포 빌드에는 들어가지 않는다.
    /// 프레임 시간 그래프, FPS 평균과 하위 1%, 프레임당 GC 할당, 그리기 호출 수, 엔티티 수를 보여 준다.
    /// 그리기 호출 수 같은 렌더 지표는 에디터와 개발 빌드에서만 값이 나온다.
    /// </summary>
    public sealed class PerfOverlay : MonoBehaviour
    {
        /// <summary>성능 표시 단계: 끔, 간단, 자세히.</summary>
        enum Mode { Off, Mini, Full }

        const int Samples = 240;          // 그래프에 쓰는 프레임 수
        const float RefreshInterval = 0.5f; // 숫자 갱신 간격(초)

        Mode _mode = Mode.Off; // F3을 눌러야 보인다

        /// <summary>디버그 모드: F3 표시가 켜져 있는 동안. 배포 빌드에서는 항상 거짓.</summary>
        public static bool DebugMode { get; private set; }
        readonly float[] _frameMs = new float[Samples];
        readonly float[] _sorted = new float[Samples];
        int _head, _filled;
        float _refreshTimer;

        // 숫자 요약. 갱신 간격마다 한 번만 계산하고 문자열도 그때만 만든다.
        float _avgFps, _lowFps, _maxMs;
        int _spikes;
        string _summary = "";
        string _detail = "";

        ProfilerRecorder _gcAlloc, _drawCalls, _setPass, _triangles, _usedMemory;

        World _world;
        EntityQuery _debris, _blocks, _frozen, _sucked;
        float _countTimer;

        /// <summary>가장 최근 프레임 시간(ms).</summary>
        public float LastFrameMs { get; private set; }
        /// <summary>가장 최근 프레임의 GC 할당(바이트). 이 표시가 그리는 글자도 포함된다.</summary>
        public long LastGcBytes => Last(_gcAlloc);
        public int DebrisCount { get; private set; }
        public int BlockCount { get; private set; }
        public int FrozenCount { get; private set; }
        public int SuckedCount { get; private set; }
        /// <summary>그래프에 쓰는 가장 최근 구간의 하위 1% FPS.</summary>
        public float LowFps => _lowFps;
        public float AverageFps => _avgFps;

        /// <summary>지원하지 않는 지표(배포 빌드의 렌더 카운터 등)는 0으로 본다.</summary>
        static long Last(ProfilerRecorder recorder) => recorder.Valid ? recorder.LastValue : 0L;

        void OnEnable()
        {
            _gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            _usedMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");
            _drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            _setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            _triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        }

        void OnDisable()
        {
            DebugMode = false;
            _gcAlloc.Dispose();
            _usedMemory.Dispose();
            _drawCalls.Dispose();
            _setPass.Dispose();
            _triangles.Dispose();
        }

        void Update()
        {
            Keyboard key = Keyboard.current;
            if (key != null && key.f3Key.wasPressedThisFrame) {
                _mode = (Mode)(((int)_mode + 1) % 3);
                DebugMode = _mode != Mode.Off;
            }

            float ms = Time.unscaledDeltaTime * 1000f;
            LastFrameMs = ms;
            _frameMs[_head] = ms;
            _head = (_head + 1) % Samples;
            if (_filled < Samples) _filled++;

            _countTimer += Time.unscaledDeltaTime;
            if (_countTimer >= 0.25f)
            {
                _countTimer = 0f;
                CountEntities();
            }

            _refreshTimer += Time.unscaledDeltaTime;
            if (_refreshTimer >= RefreshInterval)
            {
                _refreshTimer = 0f;
                Summarize();
            }
        }

        /// <summary>월드가 바뀌었으면(씬 다시 불러오기 등) 쿼리를 다시 만든다.</summary>
        void CountEntities()
        {
            World world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated) return;

            if (world != _world)
            {
                _world = world;
                EntityManager em = world.EntityManager;
                _debris = em.CreateEntityQuery(typeof(BoxTag));
                _blocks = em.CreateEntityQuery(typeof(VoxelBlock));
                _frozen = em.CreateEntityQuery(typeof(BoxFrozen));
                _sucked = em.CreateEntityQuery(typeof(BoxSucked));
            }

            DebrisCount = _debris.CalculateEntityCount();
            BlockCount = _blocks.CalculateEntityCount();
            FrozenCount = _frozen.CalculateEntityCount();
            SuckedCount = _sucked.CalculateEntityCount();
        }

        void Summarize()
        {
            if (_filled == 0) return;

            float sum = 0f;
            _maxMs = 0f;
            _spikes = 0;
            for (int i = 0; i < _filled; i++)
            {
                float v = _frameMs[i];
                _sorted[i] = v;
                sum += v;
                if (v > _maxMs) _maxMs = v;
                if (v > 33.4f) _spikes++;
            }

            System.Array.Sort(_sorted, 0, _filled);
            float avgMs = sum / _filled;
            _avgFps = 1000f / Mathf.Max(0.001f, avgMs);
            // 하위 1%: 가장 느린 1% 프레임의 평균 시간을 FPS로 바꾼 값
            int tail = Mathf.Max(1, _filled / 100);
            float tailSum = 0f;
            for (int i = _filled - tail; i < _filled; i++) tailSum += _sorted[i];
            _lowFps = 1000f / Mathf.Max(0.001f, tailSum / tail);

            _summary = $"{_avgFps:0} FPS  {avgMs:0.0} ms";
            _detail =
                $"하위1% {_lowFps:0} FPS   최대 {_maxMs:0.0} ms\n" +
                $"33ms 넘김 {_spikes}회 / {_filled}프레임\n" +
                $"GC 할당 {LastGcBytes / 1024f:0.0} KB/프레임\n" +
                $"메모리 {Last(_usedMemory) / 1048576f:0} MB\n" +
                $"드로우 {Last(_drawCalls)}  셋패스 {Last(_setPass)}  삼각형 {Last(_triangles) / 1000}K\n" +
                $"블록 {BlockCount}  조각 {DebrisCount}  굳음 {FrozenCount}  흡입중 {SuckedCount}";
        }

        void OnGUI()
        {
            if (_mode == Mode.Off || Event.current.type != EventType.Repaint) return;
            PixelUi.ApplyScale();

            bool full = _mode == Mode.Full;
            float width = 330f, height = full ? 228f : 56f;
            // 오른쪽 위는 미니맵 자리라서 그 아래에 그린다
            CaveMarkerLook map = GameData.MarkerLook;
            float top = map.MapMargin + map.MapHeight + map.MapFrame + 8f;
            var panel = new Rect(PixelUi.ScreenWidth - width - 16f, top, width, height);
            PixelUi.Panel(panel, PixelUi.Info);

            Color headColor = _avgFps >= 55f ? PixelUi.Good : _avgFps >= 30f ? PixelUi.Accent : PixelUi.Bad;
            PixelUi.Label(new Rect(panel.x + 14f, panel.y + 8f, width - 28f, 24f), _summary, 18, headColor);
            PixelUi.Label(new Rect(panel.xMax - 90f, panel.y + 10f, 76f, 20f), "F3", 14, PixelUi.Dim, TextAnchor.UpperRight);
            if (!full) return;

            DrawGraph(new Rect(panel.x + 14f, panel.y + 38f, width - 28f, 44f));
            PixelUi.Label(new Rect(panel.x + 14f, panel.y + 90f, width - 28f, 130f), _detail, 14, PixelUi.Text);
        }

        /// <summary>프레임 시간 막대 그래프. 녹색 16.7ms 이하(60 FPS), 노랑 33ms 이하, 그 위는 빨강. 높이는 50ms에서 가득 찬다.</summary>
        void DrawGraph(Rect r)
        {
            PixelUi.Fill(r, PixelUi.Ink);
            float barWidth = (r.width - 4f) / Samples;
            for (int i = 0; i < _filled; i++)
            {
                int index = (_head - _filled + i + Samples * 2) % Samples;
                float ms = _frameMs[index];
                float h = Mathf.Clamp01(ms / 50f) * (r.height - 4f);
                Color color = ms <= 16.8f ? PixelUi.Good : ms <= 33.4f ? PixelUi.Accent : PixelUi.Bad;
                PixelUi.Fill(new Rect(r.x + 2f + i * barWidth, r.yMax - 2f - h, Mathf.Max(1f, barWidth), h), color);
            }

            // 60 FPS 기준선
            PixelUi.Fill(new Rect(r.x + 2f, r.yMax - 2f - 16.7f / 50f * (r.height - 4f), r.width - 4f, 1f), new Color(1f, 1f, 1f, 0.35f));
        }
    }
}
