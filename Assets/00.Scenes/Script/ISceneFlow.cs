
using System;


// 사운드, UI 등 적용 시키기 위한 이벤트 함수 인터페이스

public interface ISceneFlow
{
    event Action SceneChanged;

}
