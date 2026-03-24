using Cysharp.Threading.Tasks;

namespace Base
{
// Note: Interface với UniTask và data
    public interface IState
    {
        // Note: Enter có thể nhận data
        UniTask Enter(object data = null);

        // Note: Update trả về UniTask
        UniTask Update();

        // Note: Exit trả về UniTask
        UniTask Exit();
    }
}