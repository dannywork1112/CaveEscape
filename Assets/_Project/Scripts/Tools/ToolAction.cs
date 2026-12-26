namespace CaveEscape
{
    /// <summary>도구의 동작 하나. 새 동작은 이 클래스를 상속해 만들고 <see cref="HandTool"/>에 끼운다.</summary>
    public abstract class ToolAction
    {
        /// <summary>버튼을 누른 순간.</summary>
        public virtual void Press() { }

        /// <summary>도구를 든 동안 매 프레임.</summary>
        public virtual void Tick(in ToolInput input) { }

        /// <summary>다른 도구로 바꿀 때.</summary>
        public virtual void Cancel() { }
    }
}
