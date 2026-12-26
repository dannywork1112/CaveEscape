using System.Collections.Generic;
using Unity.Profiling;

namespace CaveEscape
{
    /// <summary>
    /// 프로파일러 구간 표시 도구. 코드 한 구간을 감싸면 Unity 프로파일러의 CPU 모듈에 같은 이름으로 나타난다.
    /// 사용 예: <c>using (Prof.Scope("Vacuum.Release")) { ... }</c>
    /// 이름으로 마커를 찾는 사전을 쓰므로 메인 스레드 전용이다. 가장 뜨거운 곳은 <c>static readonly ProfilerMarker</c> 필드를 직접 쓰는 편이 더 싸다.
    /// 프로파일러가 꺼져 있으면 비용이 거의 없고, Burst 잡 안에서는 쓸 수 없다.
    /// </summary>
    public static class Prof
    {
        static readonly Dictionary<string, ProfilerMarker> Markers = new Dictionary<string, ProfilerMarker>();

        /// <summary>이름이 같은 구간은 같은 마커를 재사용한다.</summary>
        public static ProfilerMarker.AutoScope Scope(string name)
        {
            if (!Markers.TryGetValue(name, out ProfilerMarker marker))
            {
                marker = new ProfilerMarker(name);
                Markers.Add(name, marker);
            }

            return marker.Auto();
        }
    }
}
