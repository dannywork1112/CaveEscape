using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CaveEscape
{
    /// <summary>
    /// 성능 기록 도구. F4로 기록을 시작하고 다시 F4로 끝내면 프레임별 값을 CSV로 저장하고 요약을 로그에 남긴다.
    /// 같은 동작(예: 해머 연타, 청소기 가득 흡입, 대량 낙하)을 변경 전후에 기록해서 평균, p95, p99, 최대 프레임 시간과 GC 할당을 비교하는 용도다.
    /// 기록 중에는 새 메모리를 만들지 않도록 미리 크게 잡은 목록에만 쌓는다.
    /// 저장 위치: Application.persistentDataPath (로그에 전체 경로가 나온다).
    /// </summary>
    [RequireComponent(typeof(PerfOverlay))]
    public sealed class PerfCapture : MonoBehaviour
    {
        const int PreAllocated = 36000; // 60 FPS 기준 10분

        [Tooltip("0보다 크면 시작 후 이 시간(초)이 지나 자동으로 끝낸다")]
        [SerializeField] float _autoStopSeconds;

        PerfOverlay _overlay;
        bool _recording;
        float _startTime;
        string _label = "";
        string _lastResult = "";

        readonly List<float> _ms = new List<float>(PreAllocated);
        readonly List<long> _gc = new List<long>(PreAllocated);
        readonly List<int> _debris = new List<int>(PreAllocated);
        readonly List<int> _blocks = new List<int>(PreAllocated);
        float[] _sorted = new float[PreAllocated];

        public bool Recording => _recording;

        void Awake()
        {
            _overlay = GetComponent<PerfOverlay>();
        }

        void Update()
        {
            Keyboard key = Keyboard.current;
            if (key != null && key.f4Key.wasPressedThisFrame)
            {
                if (_recording) Stop();
                else Begin();
            }

            if (!_recording) return;

            _ms.Add(_overlay.LastFrameMs);
            _gc.Add(_overlay.LastGcBytes);
            _debris.Add(_overlay.DebrisCount);
            _blocks.Add(_overlay.BlockCount);

            if (_autoStopSeconds > 0f && Time.unscaledTime - _startTime >= _autoStopSeconds) Stop();
        }

        /// <summary>기록을 시작한다. 라벨은 파일 이름과 요약에 붙는다.</summary>
        public void Begin(string label = "")
        {
            _ms.Clear();
            _gc.Clear();
            _debris.Clear();
            _blocks.Clear();
            _label = label;
            _startTime = Time.unscaledTime;
            _recording = true;
            Debug.Log("[성능 기록] 시작. 끝내려면 F4");
        }

        /// <summary>기록을 끝내고 CSV를 저장한다. 요약 문자열을 돌려준다.</summary>
        public string Stop()
        {
            _recording = false;
            int n = _ms.Count;
            if (n == 0)
            {
                _lastResult = "기록된 프레임이 없습니다.";
                Debug.LogWarning("[성능 기록] " + _lastResult);
                return _lastResult;
            }

            if (_sorted.Length < n) _sorted = new float[n];
            double sum = 0.0;
            float max = 0f;
            int spikes = 0;
            long gcTotal = 0;
            for (int i = 0; i < n; i++)
            {
                float v = _ms[i];
                _sorted[i] = v;
                sum += v;
                if (v > max) max = v;
                if (v > 33.4f) spikes++;
                gcTotal += _gc[i];
            }

            System.Array.Sort(_sorted, 0, n);
            float avg = (float)(sum / n);
            float p50 = Percentile(n, 0.50f), p95 = Percentile(n, 0.95f), p99 = Percentile(n, 0.99f);
            float seconds = Time.unscaledTime - _startTime;

            _lastResult =
                $"[성능 기록] {_label} {seconds:0.0}초 {n}프레임  평균 {avg:0.00}ms ({1000f / avg:0} FPS)  " +
                $"p50 {p50:0.00}  p95 {p95:0.00}  p99 {p99:0.00}  최대 {max:0.00}ms  33ms 넘김 {spikes}회  " +
                $"GC 합계 {gcTotal / 1024f:0} KB ({gcTotal / 1024f / n:0.00} KB/프레임)";

            string path = Save();
            Debug.Log(_lastResult + "\n저장: " + path);
            return _lastResult;
        }

        float Percentile(int n, float p) => _sorted[Mathf.Clamp(Mathf.CeilToInt(p * n) - 1, 0, n - 1)];

        string Save()
        {
            var sb = new StringBuilder(_ms.Count * 32);
            sb.AppendLine("frame,frame_ms,gc_bytes,debris,blocks");
            for (int i = 0; i < _ms.Count; i++)
                sb.Append(i).Append(',').Append(_ms[i].ToString("0.000", System.Globalization.CultureInfo.InvariantCulture))
                  .Append(',').Append(_gc[i]).Append(',').Append(_debris[i]).Append(',').Append(_blocks[i]).Append('\n');

            string safe = string.IsNullOrEmpty(_label) ? "" : "_" + _label.Replace(' ', '_');
            string path = Path.Combine(Application.persistentDataPath, $"PerfCapture{safe}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv");
            try
            {
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[성능 기록] CSV 저장에 실패했습니다: " + e.Message);
                return "(저장 실패)";
            }

            return path;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            PixelUi.ApplyScale();

            if (_recording)
            {
                var r = new Rect(PixelUi.ScreenWidth - 346f, PixelUi.ScreenHeight - 64f, 330f, 44f);
                PixelUi.Panel(r, PixelUi.Bad);
                PixelUi.Label(r, $"● 기록 중 {Time.unscaledTime - _startTime:0}초 ({_ms.Count}프레임)  F4로 끝내기", 15, PixelUi.Text, TextAnchor.MiddleCenter);
            }
            else if (_lastResult.Length > 0)
            {
                var r = new Rect(PixelUi.ScreenWidth - 706f, PixelUi.ScreenHeight - 86f, 690f, 66f);
                PixelUi.Panel(r, PixelUi.Info);
                PixelUi.Label(new Rect(r.x + 10f, r.y + 6f, r.width - 20f, r.height - 12f), _lastResult, 12, PixelUi.Text, TextAnchor.UpperLeft, true);
            }
        }
    }
}
