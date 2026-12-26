using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 실행 중에 코드로 만든 재질·텍스처·메시를 모아 두었다가 한 번에 지운다.
    /// 이런 객체는 게임오브젝트가 사라져도 메모리에 남으므로, 만든 쪽의 OnDestroy에서 <see cref="Release"/>를 부른다.
    /// 에셋으로 저장한 객체는 넣지 않는다.
    /// </summary>
    public sealed class RuntimeResources
    {
        readonly List<Object> _items = new List<Object>();

        /// <summary>지울 목록에 넣고 그대로 돌려준다.</summary>
        public T Own<T>(T item) where T : Object
        {
            if (item != null) _items.Add(item);
            return item;
        }

        /// <summary>모은 객체를 모두 지운다. 실행 중이 아닐 때(에디터 굽기)는 아무것도 지우지 않는다.</summary>
        public void Release()
        {
            if (Application.isPlaying)
                foreach (Object item in _items)
                    if (item != null) Object.Destroy(item);
            _items.Clear();
        }
    }
}
