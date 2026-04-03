using UnityEngine;
using LazyPan;
using UnityEngine.InputSystem;

namespace LazyPan {
    
    /// <summary>
    /// #退出游戏#
    /// </summary>
    
    public class Behaviour_Input_QuitGame : Behaviour {

        public Behaviour_Input_QuitGame(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
            // 注册 ESC 按键输入
            InputRegister.Instance.Load(InputRegister.ESCAPE, OnEscape);
        }

        private void OnEscape(InputAction.CallbackContext ctx) {
            if (ctx.performed) {
                QuitGame();
            }
        }

        private void QuitGame() {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public override void DelayedExecute() {
            throw new System.NotImplementedException();
        }

        public override void Clear() {
            InputRegister.Instance.UnLoad(InputRegister.ESCAPE, OnEscape);
            base.Clear();
        }
    }
}
